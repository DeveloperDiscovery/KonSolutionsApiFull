using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Application.Services.Ubl;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

/// <summary>Genera el XML UBL 2.1 del comprobante de venta, lo firma con el certificado de la configuracion de emision electronica y lo guarda. El envio a SUNAT es otra fase.</summary>
public class RegistroVentasXmlService : IRegistroVentasXmlService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(RegistroVentasXmlService);
    private readonly IRegistroVentasXmlRepository _repo;
    private readonly IConfiguracionEmisionElectronicaService _config;
    private readonly ErrorLogService _log;
    public RegistroVentasXmlService(IRegistroVentasXmlRepository repo, IConfiguracionEmisionElectronicaService config, ErrorLogService log) { _repo = repo; _config = config; _log = log; }

    public async Task<ApiResponse<ResultadoXmlComprobante>> GenerarAsync(decimal numRegistro, string codUsuario, string codEstacion)
    {
        try
        {
            var datos = await _repo.DatosXmlAsync(numRegistro);
            if (datos is null) return ApiResponse<ResultadoXmlComprobante>.Fail("El comprobante de venta no existe.");
            if (datos.COD_ESTADO_ALIAS is not ("EMI" or "REC")) return ApiResponse<ResultadoXmlComprobante>.Fail("El XML se genera de un comprobante emitido (o rechazado por SUNAT, para corregirlo): no de un borrador, aceptado ni anulado.");
            var cred = await _config.ObtenerCredencialesAsync();
            if (!cred.Success || cred.Data is null) return ApiResponse<ResultadoXmlComprobante>.Fail(cred.Message ?? "No se pudo leer la configuracion de emision electronica.");
            datos.HOR_EMISION = DateTime.Now.TimeOfDay;
            var xml = UblComprobanteGenerador.Generar(datos);
            var (firmado, hash) = FirmadorXml.Firmar(xml, cred.Data.Certificado, cred.Data.ClaveCertificado);
            var nombre = $"{datos.EMISOR_RUC}-{datos.COD_COMPROBANTE_PAGO_SUNAT:00}-{datos.NUM_COMPROBANTE_PAGO}.xml";
            await _repo.GuardarXmlAsync(numRegistro, nombre, hash, firmado, codUsuario, codEstacion);
            return ApiResponse<ResultadoXmlComprobante>.Ok(new ResultadoXmlComprobante { NOMBRE_ARCHIVO = nombre, COD_HASH = hash, XML = firmado, VAL_TOTAL = datos.VAL_TOTAL });
        }
        catch (InvalidOperationException ex) { return ApiResponse<ResultadoXmlComprobante>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GenerarAsync)); return ApiResponse<ResultadoXmlComprobante>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<ResultadoXmlComprobante>> LeerAsync(decimal numRegistro)
    {
        try
        {
            var f = await _repo.LeerXmlAsync(numRegistro);
            return f is null ? ApiResponse<ResultadoXmlComprobante>.Fail("Este comprobante aun no tiene XML generado.")
                : ApiResponse<ResultadoXmlComprobante>.Ok(new ResultadoXmlComprobante { NOMBRE_ARCHIVO = f.Value.Nombre, COD_HASH = f.Value.Hash, XML = f.Value.Xml });
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(LeerAsync)); return ApiResponse<ResultadoXmlComprobante>.Fail(ex.Message); }
    }
}
