using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class ComercialTiposUnidadComercialService : IComercialTiposUnidadComercialService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(ComercialTiposUnidadComercialService);
    private readonly IComercialTiposUnidadComercialRepository _repo;
    private readonly ErrorLogService _log;
    public ComercialTiposUnidadComercialService(IComercialTiposUnidadComercialRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>> GetAllAsync()
    {
        try { var d = (await _repo.ShowallAsync()).ToList();
              return ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetAllAsync));
              return ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<ComercialTiposUnidadComercial>> GetByIdAsync(string COD_TIPO_UNIDAD_COMERCIAL)
    {
        try { var d = await _repo.ShowbyidAsync(COD_TIPO_UNIDAD_COMERCIAL);
              return d is null ? ApiResponse<ComercialTiposUnidadComercial>.Fail("No encontrado.") : ApiResponse<ComercialTiposUnidadComercial>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync));
              return ApiResponse<ComercialTiposUnidadComercial>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync()
    {
        try { return ApiResponse<IEnumerable<ComboboxItem>>.Ok(await _repo.ShowcomboxAsync()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetComboboxAsync));
              return ApiResponse<IEnumerable<ComboboxItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComercialCanalOpcion>>> GetCanalesAsync()
    {
        try { return ApiResponse<IEnumerable<ComercialCanalOpcion>>.Ok(await _repo.CanalesAsync()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetCanalesAsync));
              return ApiResponse<IEnumerable<ComercialCanalOpcion>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComercialOperacionOpcion>>> GetOperacionesAsync()
    {
        try { return ApiResponse<IEnumerable<ComercialOperacionOpcion>>.Ok(await _repo.OperacionesAsync()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetOperacionesAsync));
              return ApiResponse<IEnumerable<ComercialOperacionOpcion>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>> SearchAsync(ComercialTiposUnidadComercialSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList();
              return ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync));
              return ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> InsertAsync(ComercialTiposUnidadComercialInsertDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.InsertAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro guardado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> UpdateAsync(ComercialTiposUnidadComercialUpdateDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.UpdateAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro actualizado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(UpdateAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> DeleteAsync(string COD_TIPO_UNIDAD_COMERCIAL)
    {
        try { var r = await _repo.DeleteAsync(COD_TIPO_UNIDAD_COMERCIAL);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro eliminado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }
}
