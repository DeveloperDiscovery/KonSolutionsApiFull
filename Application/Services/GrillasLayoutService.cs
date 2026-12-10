using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.Application.Services;

public class GrillasLayoutService : IGrillasLayoutService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(GrillasLayoutService);
    private readonly IGrillasLayoutRepository _repo;
    private readonly ErrorLogService _log;
    public GrillasLayoutService(IGrillasLayoutRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<GrillaLayout>>> ListarAsync(string codUsuario)
    {
        try { var d = (await _repo.ListarAsync(codUsuario)).ToList(); return ApiResponse<IEnumerable<GrillaLayout>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ListarAsync)); return ApiResponse<IEnumerable<GrillaLayout>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<bool>> GuardarAsync(string codUsuario, GrillaLayout dto)
    {
        try { await _repo.GuardarAsync(codUsuario, dto.COD_GRILLA, dto.DES_LAYOUT); return ApiResponse<bool>.Ok(true); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GuardarAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<bool>> RestablecerAsync(string codUsuario, string? codGrilla)
    {
        try { await _repo.RestablecerAsync(codUsuario, codGrilla); return ApiResponse<bool>.Ok(true); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(RestablecerAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }
}
