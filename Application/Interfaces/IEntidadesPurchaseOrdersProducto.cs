using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface IEntidadesPurchaseOrdersProductoRepository
{
    Task<List<EntidadesPurchaseOrdersProducto>> ShowallAsync(decimal codEntidad);
    Task SetAsync(EntidadesPurchaseOrdersProducto dto, string codUsuario, string codEstacion);
}
public interface IEntidadesPurchaseOrdersProductoService
{
    Task<ApiResponse<List<EntidadesPurchaseOrdersProducto>>> GetAllAsync(decimal codEntidad);
    Task<ApiResponse<bool>> SetAsync(EntidadesPurchaseOrdersProducto dto, string codUsuario, string codEstacion);
}
