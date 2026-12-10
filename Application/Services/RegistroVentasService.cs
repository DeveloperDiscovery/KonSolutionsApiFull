using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class RegistroVentasService : IRegistroVentasService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(RegistroVentasService);
    private readonly IRegistroVentasRepository _repo;
    private readonly ErrorLogService _log;
    public RegistroVentasService(IRegistroVentasRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    public Task<ApiResponse<RegistroVentaCombos>> LoadcombosAsync() => Run(() => _repo.LoadcombosAsync(), nameof(LoadcombosAsync));

    public async Task<ApiResponse<IEnumerable<RegistroVenta>>> SearchAsync(RegistroVentaSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList(); return ApiResponse<IEnumerable<RegistroVenta>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync)); return ApiResponse<IEnumerable<RegistroVenta>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<RegistroVentaDocumento>> GetByIdAsync(decimal numRegistro)
    {
        try { var d = await _repo.GetByIdAsync(numRegistro); return d is null ? ApiResponse<RegistroVentaDocumento>.Fail("No encontrado.") : ApiResponse<RegistroVentaDocumento>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync)); return ApiResponse<RegistroVentaDocumento>.Fail(ex.Message); }
    }

    public Task<ApiResponse<decimal>> GuardarAsync(RegistroVentaGuardarDto dto, string codUsuario, string codEstacion) => Run(() => _repo.GuardarAsync(dto, codUsuario, codEstacion), nameof(GuardarAsync));
    public Task<ApiResponse<bool>> EliminarAsync(decimal numRegistro) => Run(async () => { await _repo.EliminarAsync(numRegistro); return true; }, nameof(EliminarAsync));
    public Task<ApiResponse<int>> GuardarLineaAsync(RegistroVentaLineaGuardarDto dto, string codUsuario, string codEstacion) => Run(() => _repo.GuardarLineaAsync(dto, codUsuario, codEstacion), nameof(GuardarLineaAsync));
    public Task<ApiResponse<bool>> EliminarLineaAsync(decimal numRegistro, int numSecuencia) => Run(async () => { await _repo.EliminarLineaAsync(numRegistro, numSecuencia); return true; }, nameof(EliminarLineaAsync));
    public Task<ApiResponse<string?>> EmitirAsync(decimal numRegistro, short? serie, string codUsuario, string codEstacion) => Run(() => _repo.EmitirAsync(numRegistro, serie, codUsuario, codEstacion), nameof(EmitirAsync));
    public Task<ApiResponse<bool>> AnularAsync(decimal numRegistro, string justificacion, string codUsuario, string codEstacion) => Run(async () => { await _repo.AnularAsync(numRegistro, justificacion, codUsuario, codEstacion); return true; }, nameof(AnularAsync));
    public Task<ApiResponse<decimal>> DesdePedidoAsync(RegistroVentaDesdePedidoDto dto, string codUsuario, string codEstacion) => Run(() => _repo.DesdePedidoAsync(dto, codUsuario, codEstacion), nameof(DesdePedidoAsync));
    public Task<ApiResponse<decimal>> CrearNotaAsync(decimal numOrigen, RegistroVentaNotaDto dto, string codUsuario, string codEstacion) => Run(() => _repo.CrearNotaAsync(numOrigen, dto, codUsuario, codEstacion), nameof(CrearNotaAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaPedido>>> PedidosAsync(decimal numRegistro) => Run<IEnumerable<RegistroVentaPedido>>(async () => (await _repo.PedidosAsync(numRegistro)).ToList(), nameof(PedidosAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaPedido>>> PedidosDisponiblesAsync(decimal numRegistro) => Run<IEnumerable<RegistroVentaPedido>>(async () => (await _repo.PedidosDisponiblesAsync(numRegistro)).ToList(), nameof(PedidosDisponiblesAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaPedidoLinea>>> PedidosLineasAsync(decimal numRegistro) => Run<IEnumerable<RegistroVentaPedidoLinea>>(async () => (await _repo.PedidosLineasAsync(numRegistro)).ToList(), nameof(PedidosLineasAsync));
    public Task<ApiResponse<bool>> PedidoAsociarAsync(decimal numRegistro, RegistroVentaPedidoAsociarDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.PedidoAsociarAsync(numRegistro, dto, codUsuario, codEstacion); return true; }, nameof(PedidoAsociarAsync));
    public Task<ApiResponse<bool>> PedidoDesasociarAsync(decimal numRegistro, string codClase, string codTipo, decimal numPedido) => Run(async () => { await _repo.PedidoDesasociarAsync(numRegistro, codClase, codTipo, numPedido); return true; }, nameof(PedidoDesasociarAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaAnticipo>>> AnticiposAsync(decimal numRegistro) => Run<IEnumerable<RegistroVentaAnticipo>>(async () => (await _repo.AnticiposAsync(numRegistro)).ToList(), nameof(AnticiposAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaAnticipo>>> AnticiposDisponiblesAsync(decimal numRegistro) => Run<IEnumerable<RegistroVentaAnticipo>>(async () => (await _repo.AnticiposDisponiblesAsync(numRegistro)).ToList(), nameof(AnticiposDisponiblesAsync));
    public Task<ApiResponse<bool>> AnticipoAsociarAsync(decimal numRegistro, decimal numAnticipo, string codUsuario, string codEstacion) => Run(async () => { await _repo.AnticipoAsociarAsync(numRegistro, numAnticipo, codUsuario, codEstacion); return true; }, nameof(AnticipoAsociarAsync));
    public Task<ApiResponse<bool>> AnticipoQuitarAsync(decimal numRegistro, decimal numAnticipo) => Run(async () => { await _repo.AnticipoQuitarAsync(numRegistro, numAnticipo); return true; }, nameof(AnticipoQuitarAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaGuia>>> GuiasAsync(decimal numRegistro) => Run<IEnumerable<RegistroVentaGuia>>(async () => (await _repo.GuiasAsync(numRegistro)).ToList(), nameof(GuiasAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaGuiaLinea>>> GuiaLineasAsync(decimal numRegistro, decimal numMovimiento) => Run<IEnumerable<RegistroVentaGuiaLinea>>(async () => (await _repo.GuiaLineasAsync(numRegistro, numMovimiento)).ToList(), nameof(GuiaLineasAsync));
    public Task<ApiResponse<int>> GuiaTraerAsync(decimal numRegistro, RegistroVentaGuiaTraerDto dto, string codUsuario, string codEstacion) => Run(async () =>
    {
        if (dto.Lineas is null || dto.Lineas.Count == 0) throw new InvalidOperationException("No hay lineas de guia para traer.");
        return await _repo.GuiaTraerAsync(numRegistro, dto, codUsuario, codEstacion);
    }, nameof(GuiaTraerAsync));
    public Task<ApiResponse<IEnumerable<RegistroVentaFacturaAfectable>>> FacturasAfectablesAsync(decimal numRegistro) => Run<IEnumerable<RegistroVentaFacturaAfectable>>(async () => (await _repo.FacturasAfectablesAsync(numRegistro)).ToList(), nameof(FacturasAfectablesAsync));
    public Task<ApiResponse<bool>> FacturaAfectadaAsociarAsync(decimal numRegistro, RegistroVentaFacturaAfectadaDto dto, string codUsuario, string codEstacion) => Run(async () => { await _repo.FacturaAfectadaAsociarAsync(numRegistro, dto, codUsuario, codEstacion); return true; }, nameof(FacturaAfectadaAsociarAsync));
    public Task<ApiResponse<bool>> FacturaAfectadaQuitarAsync(decimal numRegistro) => Run(async () => { await _repo.FacturaAfectadaQuitarAsync(numRegistro); return true; }, nameof(FacturaAfectadaQuitarAsync));
    public async Task<ApiResponse<IEnumerable<RegistroVentaBusqueda>>> BuscarClientesAsync(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length < 2) return ApiResponse<IEnumerable<RegistroVentaBusqueda>>.Ok(Array.Empty<RegistroVentaBusqueda>());
        try { return ApiResponse<IEnumerable<RegistroVentaBusqueda>>.Ok((await _repo.BuscarClientesAsync(texto)).ToList()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(BuscarClientesAsync)); return ApiResponse<IEnumerable<RegistroVentaBusqueda>>.Fail(ex.Message); }
    }
    public async Task<ApiResponse<IEnumerable<RegistroVentaBusqueda>>> BuscarProductosAsync(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length < 2) return ApiResponse<IEnumerable<RegistroVentaBusqueda>>.Ok(Array.Empty<RegistroVentaBusqueda>());
        try { return ApiResponse<IEnumerable<RegistroVentaBusqueda>>.Ok((await _repo.BuscarProductosAsync(texto)).ToList()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(BuscarProductosAsync)); return ApiResponse<IEnumerable<RegistroVentaBusqueda>>.Fail(ex.Message); }
    }
}
