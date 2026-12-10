using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
namespace KonSolutionsApi.Application.Interfaces;

public interface ITablasTiposMotivoRepository
{
    Task<IEnumerable<TablasTiposMotivo>> ShowallAsync();
    Task<TablasTiposMotivo?> ShowbyidAsync(string DES_TABLA);
    Task<IEnumerable<TablasTiposMotivo>> SearchAsync(TablasTiposMotivoSearchDto dto);
    Task<WriteResult> InsertAsync(TablasTiposMotivoInsertDto dto);
    Task<WriteResult> DeleteAsync(string DES_TABLA);
    Task<IEnumerable<TablaDisponible>> TablasDisponiblesAsync();
}

public interface ITablasTiposMotivoService
{
    Task<ApiResponse<IEnumerable<TablasTiposMotivo>>> GetAllAsync();
    Task<ApiResponse<TablasTiposMotivo>> GetByIdAsync(string DES_TABLA);
    Task<ApiResponse<IEnumerable<TablasTiposMotivo>>> SearchAsync(TablasTiposMotivoSearchDto dto);
    Task<ApiResponse<WriteResult>> InsertAsync(TablasTiposMotivoInsertDto dto);
    Task<ApiResponse<WriteResult>> DeleteAsync(string DES_TABLA);
    Task<ApiResponse<IEnumerable<TablaDisponible>>> TablasDisponiblesAsync();
}
