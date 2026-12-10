using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class PoEspecificacionesService : IPoEspecificacionesService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(PoEspecificacionesService);
    private readonly IPoEspecificacionesRepository _repo;
    private readonly ErrorLogService _log;
    public PoEspecificacionesService(IPoEspecificacionesRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is >= 51150 and <= 51153) { return ApiResponse<T>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }
    public Task<ApiResponse<List<PoEspecificacion>>> GetAllAsync(decimal codEntidad, string numPurchaseOrder) => Run(() => _repo.ShowallAsync(codEntidad, numPurchaseOrder), nameof(GetAllAsync));
    public Task<ApiResponse<bool>> SetAsync(PoEspecificacionesSetDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.SetAsync(dto, codUsuario, codEstacion); return true; }, nameof(SetAsync));
}
