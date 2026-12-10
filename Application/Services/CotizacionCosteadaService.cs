using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class CotizacionCosteadaService : ICotizacionCosteadaService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(CotizacionCosteadaService);
    private readonly ICotizacionCosteadaRepository _repo;
    private readonly ErrorLogService _log;
    public CotizacionCosteadaService(ICotizacionCosteadaRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    /// <summary>Los errores de negocio del script 369 (51110-51119) se devuelven con su mensaje; el resto se registra.</summary>
    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is >= 51110 and <= 51119) { return ApiResponse<T>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    public Task<ApiResponse<CotCostCombos>> CombosAsync() => Run(() => _repo.CombosAsync(), nameof(CombosAsync));
    public Task<ApiResponse<List<CotCostListado>>> ListarAsync() => Run(() => _repo.ListarAsync(), nameof(ListarAsync));
    public async Task<ApiResponse<CotCostFicha>> ObtenerAsync(int num)
    {
        var r = await Run(() => _repo.ObtenerAsync(num), nameof(ObtenerAsync));
        if (!r.Success) return ApiResponse<CotCostFicha>.Fail(r.Message ?? "No se pudo leer la cotización.");
        return r.Data is null ? ApiResponse<CotCostFicha>.Fail("La cotización no existe.") : ApiResponse<CotCostFicha>.Ok(r.Data);
    }
    public Task<ApiResponse<int>> GuardarAsync(CotCostFicha ficha, string codUsuario, string codEstacion) => Run(() => _repo.GuardarAsync(ficha ?? new(), codUsuario, codEstacion), nameof(GuardarAsync));
    public Task<ApiResponse<bool>> AprobarAsync(int num, string codUsuario, string codEstacion) => Run(async () => { await _repo.CambiarEstadoAsync(num, "APR", codUsuario, codEstacion); return true; }, nameof(AprobarAsync));
    public Task<ApiResponse<bool>> AnularAsync(int num, string codUsuario, string codEstacion) => Run(async () => { await _repo.CambiarEstadoAsync(num, "ANU", codUsuario, codEstacion); return true; }, nameof(AnularAsync));
}
