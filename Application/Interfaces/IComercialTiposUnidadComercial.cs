using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface IComercialTiposUnidadComercialRepository
{
    Task<IEnumerable<ComercialTiposUnidadComercial>> ShowallAsync();
    Task<ComercialTiposUnidadComercial?> ShowbyidAsync(string COD_TIPO_UNIDAD_COMERCIAL);
    Task<IEnumerable<ComboboxItem>> ShowcomboxAsync();
    Task<IEnumerable<ComercialCanalOpcion>> CanalesAsync();
    Task<IEnumerable<ComercialOperacionOpcion>> OperacionesAsync();
    Task<IEnumerable<ComercialTiposUnidadComercial>> SearchAsync(ComercialTiposUnidadComercialSearchDto dto);
    Task<WriteResult> InsertAsync(ComercialTiposUnidadComercialInsertDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> UpdateAsync(ComercialTiposUnidadComercialUpdateDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> DeleteAsync(string COD_TIPO_UNIDAD_COMERCIAL);
}

public interface IComercialTiposUnidadComercialService
{
    Task<ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>> GetAllAsync();
    Task<ApiResponse<ComercialTiposUnidadComercial>> GetByIdAsync(string COD_TIPO_UNIDAD_COMERCIAL);
    Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync();
    Task<ApiResponse<IEnumerable<ComercialCanalOpcion>>> GetCanalesAsync();
    Task<ApiResponse<IEnumerable<ComercialOperacionOpcion>>> GetOperacionesAsync();
    Task<ApiResponse<IEnumerable<ComercialTiposUnidadComercial>>> SearchAsync(ComercialTiposUnidadComercialSearchDto dto);
    Task<ApiResponse<WriteResult>> InsertAsync(ComercialTiposUnidadComercialInsertDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> UpdateAsync(ComercialTiposUnidadComercialUpdateDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> DeleteAsync(string COD_TIPO_UNIDAD_COMERCIAL);
}
