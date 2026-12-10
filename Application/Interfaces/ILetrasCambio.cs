using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Interfaces;

public interface ILetrasCambioRepository
{
    Task<LetraCombos> LoadcombosAsync(string clase);
    Task<IEnumerable<LetraLista>> SearchAsync(string clase, LetraSearchDto dto);
    Task<LetraFicha?> GetByIdAsync(decimal numLetra);
    Task<decimal> GuardarAsync(string clase, LetraGuardarDto dto, string codUsuario, string codEstacion);
    Task<LetraMovimientoResultado> MovimientoAsync(decimal numLetra, LetraMovimientoDto dto, string codUsuario, string codEstacion);
    Task<IEnumerable<LetraComprobante>> DocumentosDisponiblesAsync(string clase, decimal codEntidad, string codMoneda, decimal numLetra);
    Task AnexarAsync(decimal numLetra, List<LetraCanjeDto> documentos, string codUsuario, string codEstacion);
    Task QuitarAsync(decimal numLetra, decimal numRegistro, string codUsuario, string codEstacion);
    Task<IEnumerable<CajaBancoBusqueda>> BuscarEntidadesAsync(string texto);
}

public interface ILetrasCambioService
{
    Task<ApiResponse<LetraCombos>> LoadcombosAsync(string clase);
    Task<ApiResponse<IEnumerable<LetraLista>>> SearchAsync(string clase, LetraSearchDto dto);
    Task<ApiResponse<LetraFicha>> GetByIdAsync(string clase, decimal numLetra);
    Task<ApiResponse<LetraGuardarResultado>> GuardarAsync(string clase, LetraGuardarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<LetraMovimientoResultado>> MovimientoAsync(string clase, decimal numLetra, LetraMovimientoDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<LetraComprobante>>> DocumentosDisponiblesAsync(string clase, decimal codEntidad, string codMoneda, decimal numLetra);
    Task<ApiResponse<LetraFicha>> AnexarAsync(string clase, decimal numLetra, List<LetraCanjeDto> documentos, string codUsuario, string codEstacion);
    Task<ApiResponse<LetraFicha>> QuitarAsync(string clase, decimal numLetra, decimal numRegistro, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<CajaBancoBusqueda>>> BuscarEntidadesAsync(string texto);
}
