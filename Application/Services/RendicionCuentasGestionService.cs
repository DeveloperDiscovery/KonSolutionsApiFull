using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Services;

public class RendicionCuentasGestionService : IRendicionCuentasGestionService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(RendicionCuentasGestionService);
    private readonly IRendicionCuentasGestionRepository _repo;
    private readonly ErrorLogService _log;
    public RendicionCuentasGestionService(IRendicionCuentasGestionRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    /// <summary>Los errores de negocio del script 360 (51080-51095) y del RUC / la caja se devuelven con su mensaje; el resto se registra.</summary>
    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is >= 51080 and <= 51095 or >= 50860 and <= 50870 or 50924) { return ApiResponse<T>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    public Task<ApiResponse<bool>> FondoAgregarAsync(int numRendicion, RendCtaFondoDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.FondoAgregarAsync(numRendicion, (dto ?? new()).NUM_OPERACION, codUsuario, codEstacion); return true; }, nameof(FondoAgregarAsync));
    public Task<ApiResponse<bool>> FondoQuitarAsync(int numRendicion, decimal numOperacion, string codUsuario, string codEstacion) => Run(async () => { await _repo.FondoQuitarAsync(numRendicion, numOperacion, codUsuario, codEstacion); return true; }, nameof(FondoQuitarAsync));
    public Task<ApiResponse<bool>> ComprobanteAprobarAsync(int numRendicion, int numSecuencia, bool aprobar, string codUsuario, string codEstacion) => Run(async () => { await _repo.ComprobanteAprobarAsync(numRendicion, numSecuencia, aprobar, codUsuario, codEstacion); return true; }, nameof(ComprobanteAprobarAsync));
    public Task<ApiResponse<List<KonSolutionsApi.Domain.Models.Comercial.PosCliente>>> ProveedoresBuscarAsync(string buscar) => Run(() => _repo.ProveedoresBuscarAsync(buscar), nameof(ProveedoresBuscarAsync));
    public Task<ApiResponse<KonSolutionsApi.Domain.Models.Comercial.PosCliente>> ProveedorGuardarAsync(KonSolutionsApi.Domain.Models.Comercial.PosClienteGuardarDto dto, string codUsuario, string codEstacion) => Run(() => _repo.ProveedorGuardarAsync(dto ?? new(), codUsuario, codEstacion), nameof(ProveedorGuardarAsync));
    public Task<ApiResponse<RendCtaCombos>> CombosAsync() => Run(() => _repo.CombosAsync(), nameof(CombosAsync));
    public Task<ApiResponse<List<RendCtaOperacion>>> OperacionesDisponiblesAsync(decimal? persona, string? tipoSaldo) => Run(() => _repo.OperacionesDisponiblesAsync(persona, tipoSaldo), nameof(OperacionesDisponiblesAsync));
    public Task<ApiResponse<int>> SinComprobanteAgregarAsync(int numRendicion, RendCtaSinCompDto dto, string codUsuario, string codEstacion) => Run(() => _repo.SinComprobanteAgregarAsync(numRendicion, dto ?? new(), codUsuario, codEstacion), nameof(SinComprobanteAgregarAsync));
    public Task<ApiResponse<RendSinCompConfig>> SinCompConfigAsync() => Run(() => _repo.SinCompConfigAsync(), nameof(SinCompConfigAsync));
    public Task<ApiResponse<bool>> SinCompConfigGuardarAsync(RendSinCompConfig dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.SinCompConfigGuardarAsync(dto ?? new(), codUsuario, codEstacion); return true; }, nameof(SinCompConfigGuardarAsync));
    public Task<ApiResponse<int>> ImagenAgregarAsync(int numRendicion, int numSecuencia, string nombre, string tipoContenido, byte[] archivo, string codUsuario, string codEstacion) => Run(() => _repo.ImagenAgregarAsync(numRendicion, numSecuencia, nombre, tipoContenido, archivo, codUsuario, codEstacion), nameof(ImagenAgregarAsync));
    public Task<(string Nombre, string Tipo, byte[] Archivo)?> ImagenAsync(int numImagen) => _repo.ImagenAsync(numImagen);
    public Task<ApiResponse<List<RendCtaImagen>>> ImagenesAsync(int numRendicion) => Run(() => _repo.ImagenesAsync(numRendicion), nameof(ImagenesAsync));
    public Task<ApiResponse<int>> CrearAsync(RendCtaCrearDto dto, string codUsuario, string codEstacion) => Run(() => _repo.CrearAsync(dto ?? new(), codUsuario, codEstacion), nameof(CrearAsync));
    public Task<ApiResponse<int>> ComprobanteAgregarAsync(int numRendicion, RendCtaComprobanteDto dto, string codUsuario, string codEstacion) => Run(() => _repo.ComprobanteAgregarAsync(numRendicion, dto ?? new(), codUsuario, codEstacion), nameof(ComprobanteAgregarAsync));
    public Task<ApiResponse<List<RendCtaCompra>>> ComprasDisponiblesAsync(DateTime? desde, DateTime? hasta, string? search) => Run(() => _repo.ComprasDisponiblesAsync(desde, hasta, search), nameof(ComprasDisponiblesAsync));
    public Task<ApiResponse<int>> CompraAsociarAsync(int numRendicion, RendCtaAsociarDto dto, string codUsuario, string codEstacion) => Run(() => _repo.CompraAsociarAsync(numRendicion, dto ?? new(), codUsuario, codEstacion), nameof(CompraAsociarAsync));
    public Task<ApiResponse<bool>> ComprobanteQuitarAsync(int numRendicion, int numSecuencia, string codUsuario, string codEstacion) => Run(async () => { await _repo.ComprobanteQuitarAsync(numRendicion, numSecuencia, codUsuario, codEstacion); return true; }, nameof(ComprobanteQuitarAsync));
    public Task<ApiResponse<bool>> LiquidarAsync(int numRendicion, RendCtaLiquidarDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.LiquidarAsync(numRendicion, dto ?? new(), codUsuario, codEstacion); return true; }, nameof(LiquidarAsync));
    public Task<ApiResponse<bool>> ModificarAsync(int numRendicion, RendCtaModificarDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.ModificarAsync(numRendicion, dto ?? new(), codUsuario, codEstacion); return true; }, nameof(ModificarAsync));
    public Task<ApiResponse<bool>> AnularAsync(int numRendicion, RendCtaAnularDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.AnularAsync(numRendicion, dto?.DES_MOTIVO ?? "", codUsuario, codEstacion); return true; }, nameof(AnularAsync));
    public Task<ApiResponse<RendCtaListado>> ListarAsync(DateTime? desde, DateTime? hasta, string? estado, decimal? entidad) => Run(() => _repo.ListarAsync(desde, hasta, estado, entidad), nameof(ListarAsync));
}
