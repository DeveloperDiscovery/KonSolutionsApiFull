using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface IPoEspecificacionesRepository
{
    Task<List<PoEspecificacion>> ShowallAsync(decimal codEntidad, string numPurchaseOrder);
    Task SetAsync(PoEspecificacionesSetDto dto, string codUsuario, string codEstacion);
}
public interface IPoEspecificacionesService
{
    Task<ApiResponse<List<PoEspecificacion>>> GetAllAsync(decimal codEntidad, string numPurchaseOrder);
    Task<ApiResponse<bool>> SetAsync(PoEspecificacionesSetDto dto, string codUsuario, string codEstacion);
}
