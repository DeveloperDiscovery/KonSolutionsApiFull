using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Services;

public class CajaBancosService : ICajaBancosService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(CajaBancosService);
    private readonly ICajaBancosRepository _repo;
    private readonly ErrorLogService _log;
    public CajaBancosService(ICajaBancosRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    public Task<ApiResponse<CajaBancoCombos>> LoadcombosAsync(string clase) => Run(() => _repo.LoadcombosAsync(clase), nameof(LoadcombosAsync));

    public async Task<ApiResponse<IEnumerable<CajaBancoOperacion>>> SearchAsync(string clase, CajaBancoSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(clase, dto)).ToList(); return ApiResponse<IEnumerable<CajaBancoOperacion>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync)); return ApiResponse<IEnumerable<CajaBancoOperacion>>.Fail(ex.Message); }
    }

    /// <summary>La ficha solo se abre desde la pantalla de su clase: una operacion de banco no se ve desde caja.</summary>
    public async Task<ApiResponse<CajaBancoDocumento>> GetByIdAsync(string clase, decimal numOperacion)
    {
        try
        {
            var d = await _repo.GetByIdAsync(numOperacion);
            if (d is null || !string.Equals(d.Cabecera.COD_CLASE_OPERACION?.Trim(), clase, StringComparison.OrdinalIgnoreCase)) return ApiResponse<CajaBancoDocumento>.Fail("La operacion no existe.");
            return ApiResponse<CajaBancoDocumento>.Ok(d);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync)); return ApiResponse<CajaBancoDocumento>.Fail(ex.Message); }
    }

    public Task<ApiResponse<CajaBancoGuardarResultado>> GuardarAsync(string clase, CajaBancoGuardarDto dto, string codUsuario, string codEstacion)
        => Run(() => _repo.GuardarAsync(clase, dto, codUsuario, codEstacion), nameof(GuardarAsync));

    public async Task<ApiResponse<bool>> AnularAsync(string clase, decimal numOperacion, CajaBancoAnularDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var d = await _repo.GetByIdAsync(numOperacion);
            if (d is null || !string.Equals(d.Cabecera.COD_CLASE_OPERACION?.Trim(), clase, StringComparison.OrdinalIgnoreCase)) return ApiResponse<bool>.Fail("La operacion no existe.");
            await _repo.AnularAsync(numOperacion, dto.DES_JUSTIFICACION ?? string.Empty, codUsuario, codEstacion);
            return ApiResponse<bool>.Ok(true);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(AnularAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CajaBancoPorPagar>>> PorPagarAsync(decimal codEntidad, string? codMoneda, decimal numOperacion, bool cobro = false)
    {
        try { var d = (await _repo.PorPagarAsync(codEntidad, codMoneda, numOperacion, cobro)).ToList(); return ApiResponse<IEnumerable<CajaBancoPorPagar>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(PorPagarAsync)); return ApiResponse<IEnumerable<CajaBancoPorPagar>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CajaBancoBusqueda>>> BuscarEntidadesAsync(string texto, bool soloPersonas = false)
    {
        if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length < 2) return ApiResponse<IEnumerable<CajaBancoBusqueda>>.Ok(Array.Empty<CajaBancoBusqueda>());
        try { return ApiResponse<IEnumerable<CajaBancoBusqueda>>.Ok(await _repo.BuscarEntidadesAsync(texto, soloPersonas)); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(BuscarEntidadesAsync)); return ApiResponse<IEnumerable<CajaBancoBusqueda>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CajaBancoCajaSaldo>>> CajaSaldosAsync(string codCaja)
    {
        try { var d = (await _repo.CajaSaldosAsync(codCaja)).ToList(); return ApiResponse<IEnumerable<CajaBancoCajaSaldo>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CajaSaldosAsync)); return ApiResponse<IEnumerable<CajaBancoCajaSaldo>>.Fail(ex.Message); }
    }

    private async Task<ApiResponse<CajaBancoCajaSaldo>> Caja(Func<Task<CajaBancoCajaSaldo?>> f, string metodo)
    {
        try { var r = await f(); return r is null ? ApiResponse<CajaBancoCajaSaldo>.Fail("No se pudo leer la caja.") : ApiResponse<CajaBancoCajaSaldo>.Ok(r); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<CajaBancoCajaSaldo>.Fail(ex.Message); }
    }

    public Task<ApiResponse<CajaBancoCajaSaldo>> CajaAperturaAsync(string codCaja, CajaBancoAperturaDto dto, string codUsuario, string codEstacion) => Caja(() => _repo.CajaAperturaAsync(codCaja, dto, codUsuario, codEstacion), nameof(CajaAperturaAsync));
    public Task<ApiResponse<CajaBancoCajaSaldo>> CajaCierreAsync(string codCaja, string codUsuario, string codEstacion) => Caja(() => _repo.CajaCierreAsync(codCaja, codUsuario, codEstacion), nameof(CajaCierreAsync));
    public Task<ApiResponse<CajaBancoCajaSaldo>> CajaLiquidacionAsync(string codCaja, CajaBancoLiquidacionDto dto, string codUsuario, string codEstacion) => Caja(() => _repo.CajaLiquidacionAsync(codCaja, dto, codUsuario, codEstacion), nameof(CajaLiquidacionAsync));
}
