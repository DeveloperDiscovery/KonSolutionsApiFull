using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Logistica;

namespace KonSolutionsApi.Application.Services;

public class ConsumoDashboardService : IConsumoDashboardService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(ConsumoDashboardService);
    private readonly IConsumoDashboardRepository _repo;
    private readonly ErrorLogService _log;
    public ConsumoDashboardService(IConsumoDashboardRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    /// <summary>Los errores de negocio del script 321 (51040-51043) se devuelven con su mensaje; el resto se registra.</summary>
    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is >= 51040 and <= 51043) { return ApiResponse<T>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    public Task<ApiResponse<ConsumoDashboard>> DashboardAsync(ConsumoFiltro f) => Run(() => _repo.DashboardAsync(f ?? new()), nameof(DashboardAsync));
    public Task<ApiResponse<List<Perecibilidad>>> PerecibilidadAsync() => Run(() => _repo.PerecibilidadAsync(), nameof(PerecibilidadAsync));
    public Task<ApiResponse<List<PerecibilidadClasificacion>>> ClasificacionesAsync() => Run(() => _repo.ClasificacionesAsync(), nameof(ClasificacionesAsync));
    public Task<ApiResponse<int>> PerecibilidadGuardarAsync(PerecibilidadGuardarDto dto, string codUsuario, string codEstacion) => Run(() => _repo.PerecibilidadGuardarAsync(dto ?? new(), codUsuario, codEstacion), nameof(PerecibilidadGuardarAsync));
    public Task<ApiResponse<bool>> PerecibilidadEliminarAsync(int numPerecibilidad) => Run(async () => { await _repo.PerecibilidadEliminarAsync(numPerecibilidad); return true; }, nameof(PerecibilidadEliminarAsync));
}
