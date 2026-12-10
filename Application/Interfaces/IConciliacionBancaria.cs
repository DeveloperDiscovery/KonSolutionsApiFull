using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Interfaces;

public interface IConciliacionBancariaRepository
{
    Task<ConciliacionCombos> LoadcombosAsync();
    Task<IEnumerable<ExtractoLista>> SearchExtractosAsync(ExtractoSearchDto dto);
    Task<ExtractoDocumento?> GetExtractoAsync(decimal numExtracto);
    Task<ExtractoCargarResultado> CargarExtractoAsync(ExtractoCargarDto dto, string codUsuario, string codEstacion);
    Task AnularExtractoAsync(decimal numExtracto, string justificacion, string codUsuario, string codEstacion);
    Task<ConciliacionAutoResultado> AutoAsync(decimal numExtracto, int dias, string codUsuario, string codEstacion);
    Task<IEnumerable<ConciliacionCandidato>> CandidatosAsync(decimal numExtracto, int? numLinea, int dias);
    Task<int> ManualAsync(decimal numExtracto, ConciliacionManualDto dto, string codUsuario, string codEstacion);
    Task<ConciliacionAjusteResultado> AjusteAsync(decimal numExtracto, ConciliacionAjusteDto dto, string codUsuario, string codEstacion);
    Task IgnorarAsync(decimal numExtracto, ConciliacionIgnorarDto dto);
    Task<ConciliacionResumen> ResumenAsync(string codBanco, string numCuenta, DateTime? corte);
    Task<IEnumerable<ConciliacionLista>> SearchConciliacionesAsync(string? codBanco, string? numCuenta, string? codEstado);
    Task<ConciliacionDocumento?> GetConciliacionAsync(decimal numConciliacion);
    Task DesconciliarAsync(decimal numConciliacion, int numGrupo, string codUsuario, string codEstacion);
    Task CerrarAsync(decimal numConciliacion, ConciliacionCerrarDto dto, string codUsuario, string codEstacion);
    Task ReabrirAsync(decimal numConciliacion, string codUsuario, string codEstacion);
}

public interface IConciliacionBancariaService
{
    Task<ApiResponse<ConciliacionCombos>> LoadcombosAsync();
    Task<ApiResponse<IEnumerable<ExtractoLista>>> SearchExtractosAsync(ExtractoSearchDto dto);
    Task<ApiResponse<ExtractoDocumento>> GetExtractoAsync(decimal numExtracto);
    Task<ApiResponse<ExtractoCargarResultado>> CargarExtractoAsync(ExtractoCargarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> AnularExtractoAsync(decimal numExtracto, ExtractoAnularDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<ConciliacionAutoResultado>> AutoAsync(decimal numExtracto, ConciliacionAutoDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<ConciliacionCandidato>>> CandidatosAsync(decimal numExtracto, int? numLinea, int dias);
    Task<ApiResponse<int>> ManualAsync(decimal numExtracto, ConciliacionManualDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<ConciliacionAjusteResultado>> AjusteAsync(decimal numExtracto, ConciliacionAjusteDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> IgnorarAsync(decimal numExtracto, ConciliacionIgnorarDto dto);
    Task<ApiResponse<ConciliacionResumen>> ResumenAsync(string codBanco, string numCuenta, DateTime? corte);
    Task<ApiResponse<IEnumerable<ConciliacionLista>>> SearchConciliacionesAsync(string? codBanco, string? numCuenta, string? codEstado);
    Task<ApiResponse<ConciliacionDocumento>> GetConciliacionAsync(decimal numConciliacion);
    Task<ApiResponse<bool>> DesconciliarAsync(decimal numConciliacion, int numGrupo, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> CerrarAsync(decimal numConciliacion, ConciliacionCerrarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> ReabrirAsync(decimal numConciliacion, string codUsuario, string codEstacion);
}
