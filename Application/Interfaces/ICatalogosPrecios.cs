using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface ICatalogosPreciosRepository
{
    Task<IEnumerable<CatalogosPrecios>> ShowallAsync();
    Task<CatalogosPrecios?> ShowbyidAsync(int NUM_CATALOGO_PRECIOS);
    Task<IEnumerable<ComboboxItem>> ShowcomboxAsync();
    Task<IEnumerable<ComboboxItem>> TemporadasComboAsync(decimal? codEntidad);
    Task<IEnumerable<CatalogoClasificacion>> ClasificacionAsync();
    Task<IEnumerable<CatalogoProductoFiltro>> ProductosFiltroAsync(int numCatalogo, string? grupo, string? familia, string? subFamilia, string? tipoProducto, string? search);
    Task<IEnumerable<CatalogoComboComponente>> ComboComponentesAsync(string codProducto);
    Task<PrecioResuelto> ResolverPrecioAsync(PrecioResolverDto dto);
    Task<IEnumerable<string>> ProductosComboAsync(int numCatalogo);
    Task<WriteResult> CopiarAsync(int numOrigen, CatalogoCopiarDto dto, string codUsuario, string codEstacion);
    Task<IEnumerable<ComboboxItem>> ColeccionesComboAsync(short numTemporada, decimal? codEntidad);
    Task<IEnumerable<CatalogosPrecios>> SearchAsync(CatalogosPreciosSearchDto dto);
    Task<WriteResult> InsertAsync(CatalogosPreciosInsertDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> UpdateAsync(CatalogosPreciosUpdateDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> DeleteAsync(int NUM_CATALOGO_PRECIOS);
}

public interface ICatalogosPreciosService
{
    Task<ApiResponse<IEnumerable<CatalogosPrecios>>> GetAllAsync();
    Task<ApiResponse<CatalogosPrecios>> GetByIdAsync(int NUM_CATALOGO_PRECIOS);
    Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync();
    Task<ApiResponse<IEnumerable<ComboboxItem>>> GetTemporadasComboAsync(decimal? codEntidad);
    Task<ApiResponse<IEnumerable<CatalogoClasificacion>>> GetClasificacionAsync();
    Task<ApiResponse<IEnumerable<CatalogoProductoFiltro>>> GetProductosFiltroAsync(int numCatalogo, string? grupo, string? familia, string? subFamilia, string? tipoProducto, string? search);
    Task<ApiResponse<IEnumerable<CatalogoComboComponente>>> GetComboComponentesAsync(string codProducto);
    Task<ApiResponse<PrecioResuelto>> ResolverPrecioAsync(PrecioResolverDto dto);
    Task<ApiResponse<IEnumerable<string>>> GetProductosComboAsync(int numCatalogo);
    Task<ApiResponse<WriteResult>> CopiarAsync(int numOrigen, CatalogoCopiarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<ComboboxItem>>> GetColeccionesComboAsync(short numTemporada, decimal? codEntidad);
    Task<ApiResponse<IEnumerable<CatalogosPrecios>>> SearchAsync(CatalogosPreciosSearchDto dto);
    Task<ApiResponse<WriteResult>> InsertAsync(CatalogosPreciosInsertDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> UpdateAsync(CatalogosPreciosUpdateDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> DeleteAsync(int NUM_CATALOGO_PRECIOS);
}