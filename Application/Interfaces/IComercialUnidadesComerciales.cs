using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface IComercialUnidadesComercialesRepository
{
    Task<IEnumerable<ComercialUnidadesComerciales>> ShowallAsync();
    Task<ComercialUnidadesComerciales?> ShowbyidAsync(short NUM_UNIDAD_COMERCIAL);
    Task<IEnumerable<ComboboxItem>> ShowcomboxAsync();
    Task<IEnumerable<ComercialUnidadesComerciales>> SearchAsync(ComercialUnidadesComercialesSearchDto dto);
    Task<IEnumerable<ComercialUnidadesComerciales>> PorZonaAsync(string COD_SUCURSAL, string COD_ZONIFICACION);
    Task<WriteResult> InsertAsync(ComercialUnidadesComercialesInsertDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> UpdateAsync(ComercialUnidadesComercialesUpdateDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> UbicarAsync(ComercialUnidadesComercialesUbicarDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> DeleteAsync(short NUM_UNIDAD_COMERCIAL);
    Task<ComercialLockerConfig?> LockerAsync(short NUM_UNIDAD_COMERCIAL);
    Task<string?> ZonaPlanoAsync(string COD_SUCURSAL, string COD_ZONIFICACION);
    Task<IEnumerable<ComercialSubUnidad>> CasillerosAsync(short NUM_UNIDAD_COMERCIAL);
    Task<WriteResult> GenerarCasillerosAsync(ComercialLockerGenerarDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> ActualizarSubUnidadAsync(ComercialSubUnidadUpdateDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> QuitarCasillerosAsync(short NUM_UNIDAD_COMERCIAL, string codUsuario, string codEstacion);
}

public interface IComercialUnidadesComercialesService
{
    Task<ApiResponse<IEnumerable<ComercialUnidadesComerciales>>> GetAllAsync();
    Task<ApiResponse<ComercialUnidadesComerciales>> GetByIdAsync(short NUM_UNIDAD_COMERCIAL);
    Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync();
    Task<ApiResponse<IEnumerable<ComercialUnidadesComerciales>>> SearchAsync(ComercialUnidadesComercialesSearchDto dto);
    Task<ApiResponse<IEnumerable<ComercialUnidadesComerciales>>> PorZonaAsync(string COD_SUCURSAL, string COD_ZONIFICACION);
    Task<ApiResponse<WriteResult>> InsertAsync(ComercialUnidadesComercialesInsertDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> UpdateAsync(ComercialUnidadesComercialesUpdateDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> UbicarAsync(ComercialUnidadesComercialesUbicarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> DeleteAsync(short NUM_UNIDAD_COMERCIAL);
    Task<ApiResponse<ComercialLockerConfig>> LockerAsync(short NUM_UNIDAD_COMERCIAL);
    Task<ApiResponse<string>> ZonaPlanoAsync(string COD_SUCURSAL, string COD_ZONIFICACION);
    Task<ApiResponse<IEnumerable<ComercialSubUnidad>>> CasillerosAsync(short NUM_UNIDAD_COMERCIAL);
    Task<ApiResponse<WriteResult>> GenerarCasillerosAsync(ComercialLockerGenerarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> ActualizarSubUnidadAsync(ComercialSubUnidadUpdateDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> QuitarCasillerosAsync(short NUM_UNIDAD_COMERCIAL, string codUsuario, string codEstacion);
}
