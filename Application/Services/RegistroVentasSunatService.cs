using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Application.Services.Ubl;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;
using Microsoft.Extensions.Configuration;

namespace KonSolutionsApi.Application.Services;

/// <summary>F6 y F7: envio a SUNAT (o a un OSE), resumenes diarios, bajas y PDF. El proveedor se elige en appsettings: EmisionElectronica:Proveedor = SUNAT (por defecto) u OSE (con EmisionElectronica:UrlOse);
/// el OSE debe exponer el mismo servicio SOAP billService. En SUNAT, PRUEBAS usa el ambiente beta y PRODUCCION el real. Las credenciales salen de la configuracion de emision electronica (RUC + usuario SOL y clave SOL).</summary>
public class RegistroVentasSunatService : IRegistroVentasSunatService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(RegistroVentasSunatService);
    private readonly IRegistroVentasSunatRepository _repo;
    private readonly IRegistroVentasXmlRepository _xmlRepo;
    private readonly IRegistroVentasXmlService _xml;
    private readonly IConfiguracionEmisionElectronicaService _config;
    private readonly IHttpClientFactory _http;
    private readonly IConfiguration _cfg;
    private readonly ErrorLogService _log;
    public RegistroVentasSunatService(IRegistroVentasSunatRepository repo, IRegistroVentasXmlRepository xmlRepo, IRegistroVentasXmlService xml, IConfiguracionEmisionElectronicaService config, IHttpClientFactory http, IConfiguration cfg, ErrorLogService log)
    { _repo = repo; _xmlRepo = xmlRepo; _xml = xml; _config = config; _http = http; _cfg = cfg; _log = log; }

    /// <summary>Permite sustituir el cliente en las pruebas.</summary>
    public Func<CredencialesEmisionElectronicaLocal, SunatSoapCliente>? FabricaCliente { get; set; }
    public record CredencialesEmisionElectronicaLocal(string Ruc, string Usuario, string Clave, string Ambiente);

    private async Task<(SunatSoapCliente? Cli, string? Error)> ClienteAsync(string ruc)
    {
        var cred = await _config.ObtenerCredencialesAsync();
        if (!cred.Success || cred.Data is null) return (null, cred.Message ?? "No se pudo leer la configuracion de emision electronica.");
        var local = new CredencialesEmisionElectronicaLocal(ruc, cred.Data.UsuarioSol, cred.Data.ClaveSol, cred.Data.Ambiente);
        if (FabricaCliente is not null) return (FabricaCliente(local), null);
        var ose = string.Equals(_cfg["EmisionElectronica:Proveedor"], "OSE", StringComparison.OrdinalIgnoreCase);
        string url;
        if (ose) { url = _cfg["EmisionElectronica:UrlOse"] ?? ""; if (string.IsNullOrWhiteSpace(url)) return (null, "Falta EmisionElectronica:UrlOse en appsettings para enviar por el OSE."); }
        else url = string.Equals(cred.Data.Ambiente, "PRODUCCION", StringComparison.OrdinalIgnoreCase) ? SunatSoapCliente.UrlProduccion : SunatSoapCliente.UrlBeta;
        var http = _http.CreateClient(); http.Timeout = TimeSpan.FromSeconds(60);
        return (new SunatSoapCliente(http, url, ruc + cred.Data.UsuarioSol, cred.Data.ClaveSol), null);
    }

    // ───────── F6: un comprobante ─────────
    public async Task<ApiResponse<SunatResultadoDto>> EnviarComprobanteAsync(decimal numRegistro, string codUsuario, string codEstacion)
    {
        try
        {
            var datos = await _xmlRepo.DatosXmlAsync(numRegistro);
            if (datos is null) return ApiResponse<SunatResultadoDto>.Fail("El comprobante de venta no existe.");
            if (datos.COD_ESTADO_ALIAS is not ("EMI" or "REC")) return ApiResponse<SunatResultadoDto>.Fail("Solo se envia un comprobante emitido (o rechazado, para reenviarlo corregido).");
            var sunat = datos.COD_COMPROBANTE_PAGO_SUNAT; var deBoleta = sunat == 3 || (sunat is 7 or 8 && datos.ORIGEN_COD_SUNAT == 3);
            if (deBoleta) return ApiResponse<SunatResultadoDto>.Fail("Las boletas y sus notas se informan en el RESUMEN DIARIO (Resumenes SUNAT), no una a una.");
            // el XML firmado: el guardado, o se genera (un comprobante rechazado se regenera)
            var guardado = datos.COD_ESTADO_ALIAS == "EMI" ? await _xmlRepo.LeerXmlAsync(numRegistro) : null;
            string nombre, xml;
            if (guardado is not null) { nombre = guardado.Value.Nombre; xml = guardado.Value.Xml; }
            else
            {
                var g = await _xml.GenerarAsync(numRegistro, codUsuario, codEstacion);
                if (!g.Success || g.Data is null) return ApiResponse<SunatResultadoDto>.Fail(g.Message ?? "No se pudo generar el XML.");
                nombre = g.Data.NOMBRE_ARCHIVO; xml = g.Data.XML;
            }
            var (cli, err) = await ClienteAsync(datos.EMISOR_RUC);
            if (cli is null) return ApiResponse<SunatResultadoDto>.Fail(err!);
            var zip = SunatSoapCliente.Comprimir(nombre, xml);
            var r = await cli.SendBillAsync(Path.ChangeExtension(nombre, ".zip"), zip);
            var resultado = r.Resultado is "ACE" or "REC" ? r.Resultado : "ERR";
            await _repo.ResultadoAsync(numRegistro, resultado, r.Codigo, r.Descripcion, r.CdrZip, codUsuario, codEstacion);
            return ApiResponse<SunatResultadoDto>.Ok(new SunatResultadoDto { Resultado = resultado, Codigo = r.Codigo, Descripcion = r.Descripcion });
        }
        catch (InvalidOperationException ex) { return ApiResponse<SunatResultadoDto>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(EnviarComprobanteAsync)); return ApiResponse<SunatResultadoDto>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<SunatEnvioHistorial>>> EnviosAsync(decimal numRegistro)
    {
        try { return ApiResponse<IEnumerable<SunatEnvioHistorial>>.Ok((await _repo.EnviosAsync(numRegistro)).ToList()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(EnviosAsync)); return ApiResponse<IEnumerable<SunatEnvioHistorial>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<byte[]>> CdrAsync(decimal numRegistro)
    {
        try { var c = await _repo.CdrAsync(numRegistro); return c is null ? ApiResponse<byte[]>.Fail("Este comprobante no tiene CDR de SUNAT.") : ApiResponse<byte[]>.Ok(c); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CdrAsync)); return ApiResponse<byte[]>.Fail(ex.Message); }
    }

    // ───────── F7: resumenes y bajas ─────────
    public async Task<ApiResponse<int>> CrearResumenAsync(ResumenCrearDto dto, string codUsuario, string codEstacion)
    {
        try { return ApiResponse<int>.Ok(await _repo.ResumenCrearAsync(dto.COD_TIPO, dto.FEC_REFERENCIA, codUsuario, codEstacion)); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CrearResumenAsync)); return ApiResponse<int>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ResumenSunat>>> ResumenesAsync(string? tipo, string? estado)
    {
        try { return ApiResponse<IEnumerable<ResumenSunat>>.Ok((await _repo.ResumenSearchAsync(tipo, estado)).ToList()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ResumenesAsync)); return ApiResponse<IEnumerable<ResumenSunat>>.Fail(ex.Message); }
    }

    /// <summary>Arma el XML del lote con los importes reales de cada comprobante (por sus lineas) y lo firma.</summary>
    private async Task<string> GenerarXmlResumenAsync(int numResumen, DatosResumenUbl datos)
    {
        foreach (var l in datos.Lineas)
        {
            var c = await _xmlRepo.DatosXmlAsync(l.NUM_REGISTRO) ?? throw new InvalidOperationException($"El comprobante {l.NUM_COMPROBANTE_PAGO} ya no existe.");
            l.CLIENTE_DOC_TIPO = c.CLIENTE_DOC_TIPO; l.CLIENTE_DOC_NUMERO = c.CLIENTE_DOC_NUMERO; l.COD_MONEDA = c.COD_MONEDA; l.ORIGEN_NUM_COMPROBANTE = c.ORIGEN_NUM_COMPROBANTE; l.ORIGEN_COD_SUNAT = c.ORIGEN_COD_SUNAT;
            var t = UblComprobanteGenerador.CalcularTotales(c.Lineas);
            l.Gravado = t.Gravado; l.Exonerado = t.Exonerado + t.Exportacion; l.Inafecto = t.Inafecto; l.Igv = t.Igv; l.Total = t.Total;
        }
        var cred = await _config.ObtenerCredencialesAsync();
        if (!cred.Success || cred.Data is null) throw new InvalidOperationException(cred.Message ?? "No se pudo leer la configuracion de emision electronica.");
        var doc = UblResumenGenerador.Generar(datos);
        var (firmado, hash) = FirmadorXml.Firmar(doc, cred.Data.Certificado, cred.Data.ClaveCertificado);
        await _repo.ResumenGuardarXmlAsync(numResumen, firmado, hash);
        return firmado;
    }

    public async Task<ApiResponse<SunatResultadoDto>> EnviarResumenAsync(int numResumen, string codUsuario, string codEstacion)
    {
        try
        {
            var datos = await _repo.ResumenDatosAsync(numResumen);
            if (datos is null) return ApiResponse<SunatResultadoDto>.Fail("El resumen no existe.");
            var leido = await _repo.ResumenLeerAsync(numResumen);
            if (leido is { Estado: "ENV" or "ACE" }) return ApiResponse<SunatResultadoDto>.Fail(leido.Value.Estado == "ENV" ? "El lote ya fue enviado: consulta su ticket." : "El lote ya fue aceptado por SUNAT.");
            var xml = leido?.Xml is { Length: > 0 } && leido.Value.Estado == "PEN" ? leido.Value.Xml : await GenerarXmlResumenAsync(numResumen, datos);
            var (cli, err) = await ClienteAsync(datos.EMISOR_RUC);
            if (cli is null) return ApiResponse<SunatResultadoDto>.Fail(err!);
            var nombre = $"{datos.EMISOR_RUC}-{datos.DES_IDENTIFICADOR}";
            var r = await cli.SendSummaryAsync(nombre + ".zip", SunatSoapCliente.Comprimir(nombre + ".xml", xml));
            if (r.Resultado == "ENV" && !string.IsNullOrWhiteSpace(r.Ticket)) { await _repo.ResumenResultadoAsync(numResumen, "ENV", r.Ticket, "0", "Ticket recibido", null, codUsuario, codEstacion); return ApiResponse<SunatResultadoDto>.Ok(new SunatResultadoDto { Resultado = "ENV", Ticket = r.Ticket, Descripcion = "Ticket recibido: consulta el resultado en unos minutos." }); }
            await _repo.ResumenResultadoAsync(numResumen, r.Resultado == "REC" ? "REC" : "ERR", null, r.Codigo, r.Descripcion, r.CdrZip, codUsuario, codEstacion);
            return ApiResponse<SunatResultadoDto>.Ok(new SunatResultadoDto { Resultado = r.Resultado == "REC" ? "REC" : "ERR", Codigo = r.Codigo, Descripcion = r.Descripcion });
        }
        catch (InvalidOperationException ex) { return ApiResponse<SunatResultadoDto>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(EnviarResumenAsync)); return ApiResponse<SunatResultadoDto>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<SunatResultadoDto>> ConsultarResumenAsync(int numResumen, string codUsuario, string codEstacion)
    {
        try
        {
            var datos = await _repo.ResumenDatosAsync(numResumen);
            var leido = await _repo.ResumenLeerAsync(numResumen);
            if (datos is null || leido is null) return ApiResponse<SunatResultadoDto>.Fail("El resumen no existe.");
            if (leido.Value.Estado is "ACE" or "REC") return ApiResponse<SunatResultadoDto>.Ok(new SunatResultadoDto { Resultado = leido.Value.Estado, Ticket = leido.Value.Ticket, Descripcion = "El lote ya tiene resultado." });
            if (string.IsNullOrWhiteSpace(leido.Value.Ticket)) return ApiResponse<SunatResultadoDto>.Fail("El lote aun no se envio: no tiene ticket.");
            var (cli, err) = await ClienteAsync(datos.EMISOR_RUC);
            if (cli is null) return ApiResponse<SunatResultadoDto>.Fail(err!);
            var r = await cli.GetStatusAsync(leido.Value.Ticket!);
            var res = r.Resultado is "ACE" or "REC" ? r.Resultado : "ERR";   // PRO / ERR: no cambian el lote
            await _repo.ResumenResultadoAsync(numResumen, res, leido.Value.Ticket, r.Codigo, r.Descripcion, r.CdrZip, codUsuario, codEstacion);
            return ApiResponse<SunatResultadoDto>.Ok(new SunatResultadoDto { Resultado = r.Resultado, Codigo = r.Codigo, Descripcion = r.Descripcion, Ticket = leido.Value.Ticket });
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ConsultarResumenAsync)); return ApiResponse<SunatResultadoDto>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<(string Nombre, string Xml)>> ResumenXmlAsync(int numResumen)
    {
        try
        {
            var datos = await _repo.ResumenDatosAsync(numResumen); var leido = await _repo.ResumenLeerAsync(numResumen);
            if (datos is null || leido is null) return ApiResponse<(string, string)>.Fail("El resumen no existe.");
            var xml = leido.Value.Xml is { Length: > 0 } ? leido.Value.Xml : await GenerarXmlResumenAsync(numResumen, datos);
            return ApiResponse<(string, string)>.Ok(($"{datos.EMISOR_RUC}-{datos.DES_IDENTIFICADOR}.xml", xml));
        }
        catch (InvalidOperationException ex) { return ApiResponse<(string, string)>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ResumenXmlAsync)); return ApiResponse<(string, string)>.Fail(ex.Message); }
    }

    // ───────── PDF ─────────
    public async Task<ApiResponse<byte[]>> PdfAsync(decimal numRegistro)
    {
        try
        {
            var d = await _xmlRepo.DatosXmlAsync(numRegistro);
            if (d is null) return ApiResponse<byte[]>.Fail("El comprobante de venta no existe.");
            if (d.COD_ESTADO_ALIAS == "BOR") return ApiResponse<byte[]>.Fail("El borrador aun no tiene numero: se emite primero.");
            await _xmlRepo.CompletarParaPdfAsync(d);
            var x = await _xmlRepo.LeerXmlAsync(numRegistro);
            return ApiResponse<byte[]>.Ok(ComprobantePdfGenerador.Generar(d, x?.Hash));
        }
        catch (InvalidOperationException ex) { return ApiResponse<byte[]>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(PdfAsync)); return ApiResponse<byte[]>.Fail(ex.Message); }
    }
}
