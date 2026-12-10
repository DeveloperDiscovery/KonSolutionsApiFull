using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Ingenieria;

namespace KonSolutionsApi.Application.Services;

public class DisenosComponenteVariantesService : IDisenosComponenteVariantesService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(DisenosComponenteVariantesService);
    private readonly IDisenosComponenteVariantesRepository _repo;
    private readonly ErrorLogService _log;
    public DisenosComponenteVariantesService(IDisenosComponenteVariantesRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is >= 51170 and <= 51173) { return ApiResponse<T>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }
    public Task<ApiResponse<List<DisenoComponenteVariante>>> GetAllAsync(string codDiseno, int numVersion, string? codSector, string? codComponente) => Run(() => _repo.ShowallAsync(codDiseno, numVersion, codSector, codComponente), nameof(GetAllAsync));
    public Task<ApiResponse<bool>> GuardarAsync(DisenoComponenteVariantesGuardarDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.GuardarAsync(dto, codUsuario, codEstacion); return true; }, nameof(GuardarAsync));
    public Task<ApiResponse<List<DisenoVarianteColor>>> ColoresAsync(string codDiseno, int numVersion) => Run(() => _repo.ColoresAsync(codDiseno, numVersion), nameof(ColoresAsync));
}
