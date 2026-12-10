using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Interfaces;

public interface IRendicionCuentasGestionRepository
{
    Task<RendCtaCombos> CombosAsync();
    Task<List<KonSolutionsApi.Domain.Models.Comercial.PosCliente>> ProveedoresBuscarAsync(string buscar);
    Task<KonSolutionsApi.Domain.Models.Comercial.PosCliente> ProveedorGuardarAsync(KonSolutionsApi.Domain.Models.Comercial.PosClienteGuardarDto dto, string codUsuario, string codEstacion);
    Task FondoAgregarAsync(int numRendicion, decimal numOperacion, string codUsuario, string codEstacion);
    Task FondoQuitarAsync(int numRendicion, decimal numOperacion, string codUsuario, string codEstacion);
    Task ComprobanteAprobarAsync(int numRendicion, int numSecuencia, bool aprobar, string codUsuario, string codEstacion);
    Task<int> CrearAsync(RendCtaCrearDto dto, string codUsuario, string codEstacion);
    Task<List<RendCtaOperacion>> OperacionesDisponiblesAsync(decimal? persona, string? tipoSaldo);
    Task<int> ComprobanteAgregarAsync(int numRendicion, RendCtaComprobanteDto dto, string codUsuario, string codEstacion);
    Task<int> SinComprobanteAgregarAsync(int numRendicion, RendCtaSinCompDto dto, string codUsuario, string codEstacion);
    Task<RendSinCompConfig> SinCompConfigAsync();
    Task SinCompConfigGuardarAsync(RendSinCompConfig dto, string codUsuario, string codEstacion);
    Task<int> ImagenAgregarAsync(int numRendicion, int numSecuencia, string nombre, string tipoContenido, byte[] archivo, string codUsuario, string codEstacion);
    Task<(string Nombre, string Tipo, byte[] Archivo)?> ImagenAsync(int numImagen);
    Task<List<RendCtaImagen>> ImagenesAsync(int numRendicion);
    Task<List<RendCtaCompra>> ComprasDisponiblesAsync(DateTime? desde, DateTime? hasta, string? search);
    Task<int> CompraAsociarAsync(int numRendicion, RendCtaAsociarDto dto, string codUsuario, string codEstacion);
    Task ComprobanteQuitarAsync(int numRendicion, int numSecuencia, string codUsuario, string codEstacion);
    Task LiquidarAsync(int numRendicion, RendCtaLiquidarDto dto, string codUsuario, string codEstacion);
    Task AnularAsync(int numRendicion, string motivo, string codUsuario, string codEstacion);
    Task ModificarAsync(int numRendicion, RendCtaModificarDto dto, string codUsuario, string codEstacion);
    Task<RendCtaListado> ListarAsync(DateTime? desde, DateTime? hasta, string? estado, decimal? entidad);
}
public interface IRendicionCuentasGestionService
{
    Task<ApiResponse<RendCtaCombos>> CombosAsync();
    Task<ApiResponse<List<KonSolutionsApi.Domain.Models.Comercial.PosCliente>>> ProveedoresBuscarAsync(string buscar);
    Task<ApiResponse<KonSolutionsApi.Domain.Models.Comercial.PosCliente>> ProveedorGuardarAsync(KonSolutionsApi.Domain.Models.Comercial.PosClienteGuardarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> FondoAgregarAsync(int numRendicion, RendCtaFondoDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> FondoQuitarAsync(int numRendicion, decimal numOperacion, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> ComprobanteAprobarAsync(int numRendicion, int numSecuencia, bool aprobar, string codUsuario, string codEstacion);
    Task<ApiResponse<int>> CrearAsync(RendCtaCrearDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<List<RendCtaOperacion>>> OperacionesDisponiblesAsync(decimal? persona, string? tipoSaldo);
    Task<ApiResponse<int>> ComprobanteAgregarAsync(int numRendicion, RendCtaComprobanteDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<int>> SinComprobanteAgregarAsync(int numRendicion, RendCtaSinCompDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<RendSinCompConfig>> SinCompConfigAsync();
    Task<ApiResponse<bool>> SinCompConfigGuardarAsync(RendSinCompConfig dto, string codUsuario, string codEstacion);
    Task<ApiResponse<int>> ImagenAgregarAsync(int numRendicion, int numSecuencia, string nombre, string tipoContenido, byte[] archivo, string codUsuario, string codEstacion);
    Task<(string Nombre, string Tipo, byte[] Archivo)?> ImagenAsync(int numImagen);
    Task<ApiResponse<List<RendCtaImagen>>> ImagenesAsync(int numRendicion);
    Task<ApiResponse<List<RendCtaCompra>>> ComprasDisponiblesAsync(DateTime? desde, DateTime? hasta, string? search);
    Task<ApiResponse<int>> CompraAsociarAsync(int numRendicion, RendCtaAsociarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> ComprobanteQuitarAsync(int numRendicion, int numSecuencia, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> LiquidarAsync(int numRendicion, RendCtaLiquidarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> AnularAsync(int numRendicion, RendCtaAnularDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> ModificarAsync(int numRendicion, RendCtaModificarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<RendCtaListado>> ListarAsync(DateTime? desde, DateTime? hasta, string? estado, decimal? entidad);
}
