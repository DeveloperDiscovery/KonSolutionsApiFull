using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Interfaces;

public interface ICajaBancosRepository
{
    Task<CajaBancoCombos> LoadcombosAsync(string clase);
    Task<IEnumerable<CajaBancoOperacion>> SearchAsync(string clase, CajaBancoSearchDto dto);
    Task<CajaBancoDocumento?> GetByIdAsync(decimal numOperacion);
    Task<CajaBancoGuardarResultado> GuardarAsync(string clase, CajaBancoGuardarDto dto, string codUsuario, string codEstacion);
    Task AnularAsync(decimal numOperacion, string justificacion, string codUsuario, string codEstacion);
    Task<IEnumerable<CajaBancoPorPagar>> PorPagarAsync(decimal codEntidad, string? codMoneda, decimal numOperacion, bool cobro = false);
    Task<IEnumerable<CajaBancoBusqueda>> BuscarEntidadesAsync(string texto, bool soloPersonas = false);
    Task<IEnumerable<CajaBancoCajaSaldo>> CajaSaldosAsync(string codCaja);
    Task<CajaBancoCajaSaldo?> CajaAperturaAsync(string codCaja, CajaBancoAperturaDto dto, string codUsuario, string codEstacion);
    Task<CajaBancoCajaSaldo?> CajaCierreAsync(string codCaja, string codUsuario, string codEstacion);
    Task<CajaBancoCajaSaldo?> CajaLiquidacionAsync(string codCaja, CajaBancoLiquidacionDto dto, string codUsuario, string codEstacion);
}

public interface ICajaBancosService
{
    Task<ApiResponse<CajaBancoCombos>> LoadcombosAsync(string clase);
    Task<ApiResponse<IEnumerable<CajaBancoOperacion>>> SearchAsync(string clase, CajaBancoSearchDto dto);
    Task<ApiResponse<CajaBancoDocumento>> GetByIdAsync(string clase, decimal numOperacion);
    Task<ApiResponse<CajaBancoGuardarResultado>> GuardarAsync(string clase, CajaBancoGuardarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> AnularAsync(string clase, decimal numOperacion, CajaBancoAnularDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<IEnumerable<CajaBancoPorPagar>>> PorPagarAsync(decimal codEntidad, string? codMoneda, decimal numOperacion, bool cobro = false);
    Task<ApiResponse<IEnumerable<CajaBancoBusqueda>>> BuscarEntidadesAsync(string texto, bool soloPersonas = false);
    Task<ApiResponse<IEnumerable<CajaBancoCajaSaldo>>> CajaSaldosAsync(string codCaja);
    Task<ApiResponse<CajaBancoCajaSaldo>> CajaAperturaAsync(string codCaja, CajaBancoAperturaDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<CajaBancoCajaSaldo>> CajaCierreAsync(string codCaja, string codUsuario, string codEstacion);
    Task<ApiResponse<CajaBancoCajaSaldo>> CajaLiquidacionAsync(string codCaja, CajaBancoLiquidacionDto dto, string codUsuario, string codEstacion);
}
