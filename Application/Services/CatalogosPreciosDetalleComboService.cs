using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class CatalogosPreciosDetalleComboService : ICatalogosPreciosDetalleComboService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(CatalogosPreciosDetalleComboService);
    private readonly ICatalogosPreciosDetalleComboRepository _repo;
    private readonly ErrorLogService _log;
    public CatalogosPreciosDetalleComboService(ICatalogosPreciosDetalleComboRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<CatalogosPreciosDetalleCombo>>> GetAllAsync(int NUM_CATALOGO_PRECIOS, string? COD_PRODUCTO)
    {
        try { var d = (await _repo.ShowallAsync(NUM_CATALOGO_PRECIOS, COD_PRODUCTO)).ToList();
              return ApiResponse<IEnumerable<CatalogosPreciosDetalleCombo>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetAllAsync));
              return ApiResponse<IEnumerable<CatalogosPreciosDetalleCombo>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<CatalogosPreciosDetalleCombo>> GetByIdAsync(int NUM_CATALOGO_PRECIOS, string COD_PRODUCTO, string COD_PRODUCTO_COMBO)
    {
        try { var d = await _repo.ShowbyidAsync(NUM_CATALOGO_PRECIOS, COD_PRODUCTO, COD_PRODUCTO_COMBO);
              return d is null ? ApiResponse<CatalogosPreciosDetalleCombo>.Fail("No encontrado.") : ApiResponse<CatalogosPreciosDetalleCombo>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync));
              return ApiResponse<CatalogosPreciosDetalleCombo>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync()
    {
        try { return ApiResponse<IEnumerable<ComboboxItem>>.Ok(await _repo.ShowcomboxAsync()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetComboboxAsync));
              return ApiResponse<IEnumerable<ComboboxItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CatalogosPreciosDetalleCombo>>> SearchAsync(CatalogosPreciosDetalleComboSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList();
              return ApiResponse<IEnumerable<CatalogosPreciosDetalleCombo>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync));
              return ApiResponse<IEnumerable<CatalogosPreciosDetalleCombo>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> InsertAsync(CatalogosPreciosDetalleComboInsertDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.InsertAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro guardado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> UpdateAsync(CatalogosPreciosDetalleComboUpdateDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.UpdateAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro modificado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(UpdateAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> DeleteAsync(int NUM_CATALOGO_PRECIOS, string COD_PRODUCTO, string COD_PRODUCTO_COMBO)
    {
        try { var r = await _repo.DeleteAsync(NUM_CATALOGO_PRECIOS, COD_PRODUCTO, COD_PRODUCTO_COMBO);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro eliminado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

}