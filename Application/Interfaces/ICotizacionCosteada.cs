using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface ICotizacionCosteadaRepository
{
    Task<CotCostCombos> CombosAsync();
    Task<List<CotCostListado>> ListarAsync();
    Task<CotCostFicha?> ObtenerAsync(int num);
    Task<int> GuardarAsync(CotCostFicha ficha, string codUsuario, string codEstacion);
    Task CambiarEstadoAsync(int num, string alias, string codUsuario, string codEstacion);
}

public interface ICotizacionCosteadaService
{
    Task<ApiResponse<CotCostCombos>> CombosAsync();
    Task<ApiResponse<List<CotCostListado>>> ListarAsync();
    Task<ApiResponse<CotCostFicha>> ObtenerAsync(int num);
    Task<ApiResponse<int>> GuardarAsync(CotCostFicha ficha, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> AprobarAsync(int num, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> AnularAsync(int num, string codUsuario, string codEstacion);
}
