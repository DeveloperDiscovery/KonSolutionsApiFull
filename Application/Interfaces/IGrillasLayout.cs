using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.Application.Interfaces;

public interface IGrillasLayoutRepository
{
    Task<IEnumerable<GrillaLayout>> ListarAsync(string codUsuario);
    Task GuardarAsync(string codUsuario, string codGrilla, string desLayout);
    Task RestablecerAsync(string codUsuario, string? codGrilla);
}

public interface IGrillasLayoutService
{
    Task<ApiResponse<IEnumerable<GrillaLayout>>> ListarAsync(string codUsuario);
    Task<ApiResponse<bool>> GuardarAsync(string codUsuario, GrillaLayout dto);
    Task<ApiResponse<bool>> RestablecerAsync(string codUsuario, string? codGrilla);
}
