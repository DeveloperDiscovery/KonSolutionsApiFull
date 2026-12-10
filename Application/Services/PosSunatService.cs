using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

/// <summary>Envio a SUNAT desde la pestana Facturacion del POS. Reutiliza el motor del Registro de Ventas; el cajero solo puede enviar los comprobantes de su turno.</summary>
public class PosSunatService
{
    private readonly IPosRepository _pos;
    private readonly IRegistroVentasSunatService _sunat;
    public PosSunatService(IPosRepository pos, IRegistroVentasSunatService sunat) { _pos = pos; _sunat = sunat; }

    private async Task<PosFacturacionFila?> DelTurnoAsync(string codUsuario, decimal numRegistro) =>
        (await _pos.FacturacionAsync(codUsuario)).FirstOrDefault(f => f.NUM_REGISTRO_COMPROBANTE == numRegistro);

    private static PosSunatResultado Mapa(SunatResultadoDto d) => new() { Resultado = d.Resultado, Codigo = d.Codigo, Descripcion = d.Descripcion, Ticket = d.Ticket };

    /// <summary>Una factura (o nota sobre factura) de mi turno.</summary>
    public async Task<ApiResponse<PosSunatResultado>> EnviarAsync(string codUsuario, decimal numRegistro, string codEstacion)
    {
        try
        {
            var f = await DelTurnoAsync(codUsuario, numRegistro);
            if (f is null) return ApiResponse<PosSunatResultado>.Fail("Ese comprobante no es de tu turno.");
            if (f.FLG_BOLETA) return ApiResponse<PosSunatResultado>.Fail("Las boletas se informan en el resumen diario, no una a una.");
            var r = await _sunat.EnviarComprobanteAsync(numRegistro, codUsuario, codEstacion);
            return r.Success && r.Data is not null ? ApiResponse<PosSunatResultado>.Ok(Mapa(r.Data)) : ApiResponse<PosSunatResultado>.Fail(r.Message ?? "No se pudo enviar a SUNAT.");
        }
        catch (Exception ex) { return ApiResponse<PosSunatResultado>.Fail(ex.Message); }
    }

    /// <summary>Todas las facturas de mi turno que aun no estan aceptadas (emitidas o rechazadas para corregir).</summary>
    public async Task<ApiResponse<PosSunatPendientes>> EnviarPendientesAsync(string codUsuario, string codEstacion)
    {
        try
        {
            var res = new PosSunatPendientes();
            foreach (var f in (await _pos.FacturacionAsync(codUsuario)).Where(x => x.FLG_EMITIDO && !x.FLG_BOLETA && x.NUM_REGISTRO_COMPROBANTE is not null && x.COD_ESTADO_ALIAS is "EMI" or "REC"))
            {
                var r = await _sunat.EnviarComprobanteAsync(f.NUM_REGISTRO_COMPROBANTE!.Value, codUsuario, codEstacion);
                res.Enviados++;
                if (!r.Success || r.Data is null) { res.Errores++; res.Detalle.Add($"{f.NUM_COMPROBANTE_PAGO}: {r.Message}"); continue; }
                if (r.Data.Resultado == "ACE") res.Aceptados++; else if (r.Data.Resultado == "REC") { res.Rechazados++; res.Detalle.Add($"{f.NUM_COMPROBANTE_PAGO}: {r.Data.Descripcion}"); } else { res.Errores++; res.Detalle.Add($"{f.NUM_COMPROBANTE_PAGO}: {r.Data.Descripcion}"); }
            }
            return ApiResponse<PosSunatPendientes>.Ok(res);
        }
        catch (Exception ex) { return ApiResponse<PosSunatPendientes>.Fail(ex.Message); }
    }

    /// <summary>Arma el resumen diario (RC) de las boletas de la fecha y lo envia a SUNAT en un solo paso.</summary>
    public async Task<ApiResponse<PosSunatResultado>> EnviarResumenBoletasAsync(string codUsuario, DateTime fecha, string codEstacion)
    {
        try
        {
            var c = await _sunat.CrearResumenAsync(new ResumenCrearDto { COD_TIPO = "RC", FEC_REFERENCIA = fecha.Date }, codUsuario, codEstacion);
            if (!c.Success) return ApiResponse<PosSunatResultado>.Fail(c.Message ?? "No se pudo armar el resumen.");
            var e = await _sunat.EnviarResumenAsync(c.Data, codUsuario, codEstacion);
            if (!e.Success || e.Data is null) return ApiResponse<PosSunatResultado>.Fail(e.Message ?? "No se pudo enviar el resumen.");
            var m = Mapa(e.Data); m.NUM_RESUMEN = c.Data; return ApiResponse<PosSunatResultado>.Ok(m);
        }
        catch (Exception ex) { return ApiResponse<PosSunatResultado>.Fail(ex.Message); }
    }

    /// <summary>Consulta a SUNAT el ticket de un resumen enviado.</summary>
    public async Task<ApiResponse<PosSunatResultado>> ConsultarResumenAsync(int numResumen, string codUsuario, string codEstacion)
    {
        try
        {
            var r = await _sunat.ConsultarResumenAsync(numResumen, codUsuario, codEstacion);
            if (!r.Success || r.Data is null) return ApiResponse<PosSunatResultado>.Fail(r.Message ?? "No se pudo consultar el resumen.");
            var m = Mapa(r.Data); m.NUM_RESUMEN = numResumen; return ApiResponse<PosSunatResultado>.Ok(m);
        }
        catch (Exception ex) { return ApiResponse<PosSunatResultado>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<byte[]>> CdrAsync(string codUsuario, decimal numRegistro) =>
        await DelTurnoAsync(codUsuario, numRegistro) is null ? ApiResponse<byte[]>.Fail("Ese comprobante no es de tu turno.") : await _sunat.CdrAsync(numRegistro);

    public async Task<ApiResponse<byte[]>> PdfAsync(string codUsuario, decimal numRegistro) =>
        await DelTurnoAsync(codUsuario, numRegistro) is null ? ApiResponse<byte[]>.Fail("Ese comprobante no es de tu turno.") : await _sunat.PdfAsync(numRegistro);
}
