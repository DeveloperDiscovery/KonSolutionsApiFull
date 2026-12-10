using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface IRegistroVentasSunatRepository
{
    Task ResultadoAsync(decimal numRegistro, string resultado, string? codigo, string? descripcion, byte[]? cdr, string codUsuario, string codEstacion);
    Task<IEnumerable<SunatEnvioHistorial>> EnviosAsync(decimal numRegistro);
    Task<byte[]?> CdrAsync(decimal numRegistro);
    Task<int> ResumenCrearAsync(string tipo, DateTime fecha, string codUsuario, string codEstacion);
    Task<IEnumerable<ResumenSunat>> ResumenSearchAsync(string? tipo, string? estado);
    Task<DatosResumenUbl?> ResumenDatosAsync(int numResumen);
    Task ResumenGuardarXmlAsync(int numResumen, string xml, string hash);
    Task<(string Id, string? Xml, string? Hash, byte[]? Cdr, string Estado, string? Ticket)?> ResumenLeerAsync(int numResumen);
    Task ResumenResultadoAsync(int numResumen, string resultado, string? ticket, string? codigo, string? descripcion, byte[]? cdr, string codUsuario, string codEstacion);
}

public class SunatResultadoDto
{
    /// <summary>ACE, REC, ERR (envio de un comprobante), ENV (lote enviado), PRO (lote en proceso).</summary>
    public string Resultado { get; set; } = "";
    public string? Codigo { get; set; }
    public string? Descripcion { get; set; }
    public string? Ticket { get; set; }
}

public interface IRegistroVentasSunatService
{
    /// <summary>Envia a SUNAT (sendBill) una factura o una nota sobre factura: genera el XML firmado si falta. Boletas y sus notas van por resumen diario.</summary>
    Task<ApiResponse<SunatResultadoDto>> EnviarComprobanteAsync(decimal numRegistro, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<SunatEnvioHistorial>>> EnviosAsync(decimal numRegistro);
    Task<ApiResponse<byte[]>> CdrAsync(decimal numRegistro);
    Task<ApiResponse<int>> CrearResumenAsync(ResumenCrearDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<ResumenSunat>>> ResumenesAsync(string? tipo, string? estado);
    /// <summary>Genera (y firma) el XML del lote si falta, lo envia (sendSummary) y guarda el ticket.</summary>
    Task<ApiResponse<SunatResultadoDto>> EnviarResumenAsync(int numResumen, string codUsuario, string codEstacion);
    /// <summary>Consulta el ticket (getStatus); si SUNAT ya proceso el lote, guarda el resultado y actualiza los comprobantes.</summary>
    Task<ApiResponse<SunatResultadoDto>> ConsultarResumenAsync(int numResumen, string codUsuario, string codEstacion);
    Task<ApiResponse<(string Nombre, string Xml)>> ResumenXmlAsync(int numResumen);
    Task<ApiResponse<byte[]>> PdfAsync(decimal numRegistro);
}
