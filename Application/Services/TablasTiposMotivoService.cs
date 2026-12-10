using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
namespace KonSolutionsApi.Application.Services;

public class TablasTiposMotivoService : ITablasTiposMotivoService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(TablasTiposMotivoService);
    private readonly ITablasTiposMotivoRepository _repo;
    private readonly ErrorLogService _log;
    public TablasTiposMotivoService(ITablasTiposMotivoRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<TablasTiposMotivo>>> GetAllAsync()
    {
        try { var d = (await _repo.ShowallAsync()).ToList(); return ApiResponse<IEnumerable<TablasTiposMotivo>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetAllAsync)); return ApiResponse<IEnumerable<TablasTiposMotivo>>.Fail(ex.Message); }
    }
    public async Task<ApiResponse<TablasTiposMotivo>> GetByIdAsync(string DES_TABLA)
    {
        try { var d = await _repo.ShowbyidAsync(DES_TABLA); return d is null ? ApiResponse<TablasTiposMotivo>.Fail("No encontrado.") : ApiResponse<TablasTiposMotivo>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync)); return ApiResponse<TablasTiposMotivo>.Fail(ex.Message); }
    }
    public async Task<ApiResponse<IEnumerable<TablasTiposMotivo>>> SearchAsync(TablasTiposMotivoSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList(); return ApiResponse<IEnumerable<TablasTiposMotivo>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync)); return ApiResponse<IEnumerable<TablasTiposMotivo>>.Fail(ex.Message); }
    }
    public async Task<ApiResponse<WriteResult>> InsertAsync(TablasTiposMotivoInsertDto dto)
    {
        try { var r = await _repo.InsertAsync(dto); return ApiResponse<WriteResult>.FromWriteResult(r, "Registro guardado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync)); return ApiResponse<WriteResult>.Fail(ex.Message); }
    }
    public async Task<ApiResponse<WriteResult>> DeleteAsync(string DES_TABLA)
    {
        try { var r = await _repo.DeleteAsync(DES_TABLA); return ApiResponse<WriteResult>.FromWriteResult(r, "Registro eliminado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync)); return ApiResponse<WriteResult>.Fail(ex.Message); }
    }
    public async Task<ApiResponse<IEnumerable<TablaDisponible>>> TablasDisponiblesAsync()
    {
        try { var d = (await _repo.TablasDisponiblesAsync()).ToList(); return ApiResponse<IEnumerable<TablaDisponible>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(TablasDisponiblesAsync)); return ApiResponse<IEnumerable<TablaDisponible>>.Fail(ex.Message); }
    }
}
