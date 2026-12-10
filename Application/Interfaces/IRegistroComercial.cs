using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Interfaces;

public interface IRegistroComercialRepository
{
    Task<RcEstructura> EstructuraAsync(string grupo, string? familia, string? sub);
    Task<List<RcCeldaResuelta>> ResolverAsync(RcResolverDto dto);
    Task<List<RcCeldaResuelta>> CrearProductosAsync(RcResolverDto dto, string codUsuario, string codEstacion);
    Task<RcPedidoMatriz> PedidoAsync(string clase, string tipo, decimal num);
}
public interface IRegistroComercialService
{
    Task<ApiResponse<RcEstructura>> EstructuraAsync(string grupo, string? familia, string? sub);
    Task<ApiResponse<List<RcCeldaResuelta>>> ResolverAsync(RcResolverDto dto);
    Task<ApiResponse<List<RcCeldaResuelta>>> CrearProductosAsync(RcResolverDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<RcPedidoMatriz>> PedidoAsync(string clase, string tipo, decimal num);
}
