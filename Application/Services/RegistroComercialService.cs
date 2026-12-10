using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class RegistroComercialService : IRegistroComercialService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(RegistroComercialService);
    private readonly IRegistroComercialRepository _repo;
    private readonly ErrorLogService _log;
    public RegistroComercialService(IRegistroComercialRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is >= 51130 and <= 51133) { return ApiResponse<T>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }
    public Task<ApiResponse<RcEstructura>> EstructuraAsync(string grupo, string? familia, string? sub) => Run(() => _repo.EstructuraAsync(grupo, familia, sub), nameof(EstructuraAsync));
    public Task<ApiResponse<List<RcCeldaResuelta>>> ResolverAsync(RcResolverDto dto) => Run(() => _repo.ResolverAsync(dto ?? new()), nameof(ResolverAsync));
    public Task<ApiResponse<RcPedidoMatriz>> PedidoAsync(string clase, string tipo, decimal num) => Run(() => _repo.PedidoAsync(clase, tipo, num), nameof(PedidoAsync));
    public Task<ApiResponse<List<RcCeldaResuelta>>> CrearProductosAsync(RcResolverDto dto, string codUsuario, string codEstacion) => Run(() => _repo.CrearProductosAsync(dto ?? new(), codUsuario, codEstacion), nameof(CrearProductosAsync));
}
