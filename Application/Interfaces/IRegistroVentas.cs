using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface IRegistroVentasRepository
{
    Task<RegistroVentaCombos> LoadcombosAsync();
    Task<IEnumerable<RegistroVenta>> SearchAsync(RegistroVentaSearchDto dto);
    Task<RegistroVentaDocumento?> GetByIdAsync(decimal numRegistro);
    Task<decimal> GuardarAsync(RegistroVentaGuardarDto dto, string codUsuario, string codEstacion);
    Task EliminarAsync(decimal numRegistro);
    Task<int> GuardarLineaAsync(RegistroVentaLineaGuardarDto dto, string codUsuario, string codEstacion);
    Task EliminarLineaAsync(decimal numRegistro, int numSecuencia);
    Task<string?> EmitirAsync(decimal numRegistro, short? serie, string codUsuario, string codEstacion);
    Task AnularAsync(decimal numRegistro, string justificacion, string codUsuario, string codEstacion);
    Task<decimal> DesdePedidoAsync(RegistroVentaDesdePedidoDto dto, string codUsuario, string codEstacion);
    Task<decimal> CrearNotaAsync(decimal numOrigen, RegistroVentaNotaDto dto, string codUsuario, string codEstacion);
    Task<IEnumerable<RegistroVentaBusqueda>> BuscarClientesAsync(string texto);
    Task<IEnumerable<RegistroVentaBusqueda>> BuscarProductosAsync(string texto);
    Task<IEnumerable<RegistroVentaPedido>> PedidosAsync(decimal numRegistro);
    Task<IEnumerable<RegistroVentaPedido>> PedidosDisponiblesAsync(decimal numRegistro);
    Task<IEnumerable<RegistroVentaPedidoLinea>> PedidosLineasAsync(decimal numRegistro);
    Task PedidoAsociarAsync(decimal numRegistro, RegistroVentaPedidoAsociarDto dto, string codUsuario, string codEstacion);
    Task PedidoDesasociarAsync(decimal numRegistro, string codClase, string codTipo, decimal numPedido);
    Task<IEnumerable<RegistroVentaAnticipo>> AnticiposAsync(decimal numRegistro);
    Task<IEnumerable<RegistroVentaAnticipo>> AnticiposDisponiblesAsync(decimal numRegistro);
    Task AnticipoAsociarAsync(decimal numRegistro, decimal numAnticipo, string codUsuario, string codEstacion);
    Task AnticipoQuitarAsync(decimal numRegistro, decimal numAnticipo);
    Task<IEnumerable<RegistroVentaGuia>> GuiasAsync(decimal numRegistro);
    Task<IEnumerable<RegistroVentaGuiaLinea>> GuiaLineasAsync(decimal numRegistro, decimal numMovimiento);
    Task<int> GuiaTraerAsync(decimal numRegistro, RegistroVentaGuiaTraerDto dto, string codUsuario, string codEstacion);
    Task<IEnumerable<RegistroVentaFacturaAfectable>> FacturasAfectablesAsync(decimal numRegistro);
    Task FacturaAfectadaAsociarAsync(decimal numRegistro, RegistroVentaFacturaAfectadaDto dto, string codUsuario, string codEstacion);
    Task FacturaAfectadaQuitarAsync(decimal numRegistro);
}

public interface IRegistroVentasService
{
    Task<ApiResponse<RegistroVentaCombos>> LoadcombosAsync();
    Task<ApiResponse<IEnumerable<RegistroVenta>>> SearchAsync(RegistroVentaSearchDto dto);
    Task<ApiResponse<RegistroVentaDocumento>> GetByIdAsync(decimal numRegistro);
    Task<ApiResponse<decimal>> GuardarAsync(RegistroVentaGuardarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> EliminarAsync(decimal numRegistro);
    Task<ApiResponse<int>> GuardarLineaAsync(RegistroVentaLineaGuardarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> EliminarLineaAsync(decimal numRegistro, int numSecuencia);
    Task<ApiResponse<string?>> EmitirAsync(decimal numRegistro, short? serie, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> AnularAsync(decimal numRegistro, string justificacion, string codUsuario, string codEstacion);
    Task<ApiResponse<decimal>> DesdePedidoAsync(RegistroVentaDesdePedidoDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<decimal>> CrearNotaAsync(decimal numOrigen, RegistroVentaNotaDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<RegistroVentaBusqueda>>> BuscarClientesAsync(string texto);
    Task<ApiResponse<IEnumerable<RegistroVentaBusqueda>>> BuscarProductosAsync(string texto);
    Task<ApiResponse<IEnumerable<RegistroVentaPedido>>> PedidosAsync(decimal numRegistro);
    Task<ApiResponse<IEnumerable<RegistroVentaPedido>>> PedidosDisponiblesAsync(decimal numRegistro);
    Task<ApiResponse<IEnumerable<RegistroVentaPedidoLinea>>> PedidosLineasAsync(decimal numRegistro);
    Task<ApiResponse<bool>> PedidoAsociarAsync(decimal numRegistro, RegistroVentaPedidoAsociarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> PedidoDesasociarAsync(decimal numRegistro, string codClase, string codTipo, decimal numPedido);
    Task<ApiResponse<IEnumerable<RegistroVentaAnticipo>>> AnticiposAsync(decimal numRegistro);
    Task<ApiResponse<IEnumerable<RegistroVentaAnticipo>>> AnticiposDisponiblesAsync(decimal numRegistro);
    Task<ApiResponse<bool>> AnticipoAsociarAsync(decimal numRegistro, decimal numAnticipo, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> AnticipoQuitarAsync(decimal numRegistro, decimal numAnticipo);
    Task<ApiResponse<IEnumerable<RegistroVentaGuia>>> GuiasAsync(decimal numRegistro);
    Task<ApiResponse<IEnumerable<RegistroVentaGuiaLinea>>> GuiaLineasAsync(decimal numRegistro, decimal numMovimiento);
    Task<ApiResponse<int>> GuiaTraerAsync(decimal numRegistro, RegistroVentaGuiaTraerDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<RegistroVentaFacturaAfectable>>> FacturasAfectablesAsync(decimal numRegistro);
    Task<ApiResponse<bool>> FacturaAfectadaAsociarAsync(decimal numRegistro, RegistroVentaFacturaAfectadaDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> FacturaAfectadaQuitarAsync(decimal numRegistro);
}

public interface IRegistroVentasXmlRepository
{
    Task<DatosComprobanteUbl?> DatosXmlAsync(decimal numRegistro);
    /// <summary>Conceptos completos del comprobante y logo de la empresa, para el PDF.</summary>
    Task CompletarParaPdfAsync(DatosComprobanteUbl datos);
    Task GuardarXmlAsync(decimal numRegistro, string nombre, string hash, string xml, string codUsuario, string codEstacion);
    Task<(string Nombre, string Hash, string Xml)?> LeerXmlAsync(decimal numRegistro);
}

public interface IRegistroVentasXmlService
{
    /// <summary>Genera, firma y guarda el XML del comprobante (emitido o rechazado). Devuelve el nombre, el hash y el total.</summary>
    Task<ApiResponse<ResultadoXmlComprobante>> GenerarAsync(decimal numRegistro, string codUsuario, string codEstacion);
    Task<ApiResponse<ResultadoXmlComprobante>> LeerAsync(decimal numRegistro);
}
