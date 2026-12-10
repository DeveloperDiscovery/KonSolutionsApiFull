using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;

namespace KonSolutionsApi.Application.Services;

public class EntidadesTipoPrecioService : IEntidadesTipoPrecioService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(EntidadesTipoPrecioService);
    private readonly IEntidadesTipoPrecioRepository _repo;
    private readonly ErrorLogService _log;
    public EntidadesTipoPrecioService(IEntidadesTipoPrecioRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51120) { return ApiResponse<T>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }
    public Task<ApiResponse<int?>> ObtenerAsync(decimal codEntidad) => Run(() => _repo.ObtenerAsync(codEntidad), nameof(ObtenerAsync));
    public Task<ApiResponse<bool>> AsignarAsync(decimal codEntidad, int? codTipoPrecio, string codUsuario, string codEstacion) => Run(async () => { await _repo.AsignarAsync(codEntidad, codTipoPrecio, codUsuario, codEstacion); return true; }, nameof(AsignarAsync));
}
