using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class CatalogosPreciosService : ICatalogosPreciosService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(CatalogosPreciosService);
    private readonly ICatalogosPreciosRepository _repo;
    private readonly ErrorLogService _log;
    public CatalogosPreciosService(ICatalogosPreciosRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<CatalogosPrecios>>> GetAllAsync()
    {
        try { var d = (await _repo.ShowallAsync()).ToList();
              return ApiResponse<IEnumerable<CatalogosPrecios>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetAllAsync));
              return ApiResponse<IEnumerable<CatalogosPrecios>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<CatalogosPrecios>> GetByIdAsync(int NUM_CATALOGO_PRECIOS)
    {
        try { var d = await _repo.ShowbyidAsync(NUM_CATALOGO_PRECIOS);
              return d is null ? ApiResponse<CatalogosPrecios>.Fail("No encontrado.") : ApiResponse<CatalogosPrecios>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync));
              return ApiResponse<CatalogosPrecios>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComboboxItem>>> GetTemporadasComboAsync(decimal? codEntidad)
    {
        try { return ApiResponse<IEnumerable<ComboboxItem>>.Ok(await _repo.TemporadasComboAsync(codEntidad)); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetTemporadasComboAsync));
              return ApiResponse<IEnumerable<ComboboxItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComboboxItem>>> GetColeccionesComboAsync(short numTemporada, decimal? codEntidad)
    {
        try { return ApiResponse<IEnumerable<ComboboxItem>>.Ok(await _repo.ColeccionesComboAsync(numTemporada, codEntidad)); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetColeccionesComboAsync));
              return ApiResponse<IEnumerable<ComboboxItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CatalogoClasificacion>>> GetClasificacionAsync()
    {
        try { var d = (await _repo.ClasificacionAsync()).ToList(); return ApiResponse<IEnumerable<CatalogoClasificacion>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetClasificacionAsync));
              return ApiResponse<IEnumerable<CatalogoClasificacion>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CatalogoProductoFiltro>>> GetProductosFiltroAsync(int numCatalogo, string? grupo, string? familia, string? subFamilia, string? tipoProducto, string? search)
    {
        try { var d = (await _repo.ProductosFiltroAsync(numCatalogo, grupo, familia, subFamilia, tipoProducto, search)).ToList(); return ApiResponse<IEnumerable<CatalogoProductoFiltro>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetProductosFiltroAsync));
              return ApiResponse<IEnumerable<CatalogoProductoFiltro>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> CopiarAsync(int numOrigen, CatalogoCopiarDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.CopiarAsync(numOrigen, dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Catálogo copiado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CopiarAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<string>>> GetProductosComboAsync(int numCatalogo)
    {
        try { var d = (await _repo.ProductosComboAsync(numCatalogo)).ToList(); return ApiResponse<IEnumerable<string>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetProductosComboAsync));
              return ApiResponse<IEnumerable<string>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CatalogoComboComponente>>> GetComboComponentesAsync(string codProducto)
    {
        try { var d = (await _repo.ComboComponentesAsync(codProducto)).ToList(); return ApiResponse<IEnumerable<CatalogoComboComponente>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetComboComponentesAsync));
              return ApiResponse<IEnumerable<CatalogoComboComponente>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PrecioResuelto>> ResolverPrecioAsync(PrecioResolverDto dto)
    {
        try { return ApiResponse<PrecioResuelto>.Ok(await _repo.ResolverPrecioAsync(dto)); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ResolverPrecioAsync));
              return ApiResponse<PrecioResuelto>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync()
    {
        try { return ApiResponse<IEnumerable<ComboboxItem>>.Ok(await _repo.ShowcomboxAsync()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetComboboxAsync));
              return ApiResponse<IEnumerable<ComboboxItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CatalogosPrecios>>> SearchAsync(CatalogosPreciosSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList();
              return ApiResponse<IEnumerable<CatalogosPrecios>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync));
              return ApiResponse<IEnumerable<CatalogosPrecios>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> InsertAsync(CatalogosPreciosInsertDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.InsertAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro guardado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> UpdateAsync(CatalogosPreciosUpdateDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.UpdateAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro modificado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(UpdateAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> DeleteAsync(int NUM_CATALOGO_PRECIOS)
    {
        try { var r = await _repo.DeleteAsync(NUM_CATALOGO_PRECIOS);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro eliminado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

}