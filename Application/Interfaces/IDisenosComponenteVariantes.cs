using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Ingenieria;

namespace KonSolutionsApi.Application.Interfaces;

public interface IDisenosComponenteVariantesRepository
{
    Task<List<DisenoComponenteVariante>> ShowallAsync(string codDiseno, int numVersion, string? codSector, string? codComponente);
    Task GuardarAsync(DisenoComponenteVariantesGuardarDto dto, string codUsuario, string codEstacion);
    Task<List<DisenoVarianteColor>> ColoresAsync(string codDiseno, int numVersion);
}
public interface IDisenosComponenteVariantesService
{
    Task<ApiResponse<List<DisenoComponenteVariante>>> GetAllAsync(string codDiseno, int numVersion, string? codSector, string? codComponente);
    Task<ApiResponse<bool>> GuardarAsync(DisenoComponenteVariantesGuardarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<List<DisenoVarianteColor>>> ColoresAsync(string codDiseno, int numVersion);
}
