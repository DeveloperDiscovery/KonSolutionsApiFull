using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Services;

public class LetrasCambioService : ILetrasCambioService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(LetrasCambioService);
    private readonly ILetrasCambioRepository _repo;
    private readonly ErrorLogService _log;
    public LetrasCambioService(ILetrasCambioRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    public Task<ApiResponse<LetraCombos>> LoadcombosAsync(string clase) => Run(() => _repo.LoadcombosAsync(clase), nameof(LoadcombosAsync));

    public async Task<ApiResponse<IEnumerable<LetraLista>>> SearchAsync(string clase, LetraSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(clase, dto)).ToList(); return ApiResponse<IEnumerable<LetraLista>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync)); return ApiResponse<IEnumerable<LetraLista>>.Fail(ex.Message); }
    }

    /// <summary>La ficha solo se abre desde la pantalla de su clase: una letra por pagar no se ve desde por cobrar.</summary>
    public async Task<ApiResponse<LetraFicha>> GetByIdAsync(string clase, decimal numLetra)
    {
        try
        {
            var d = await _repo.GetByIdAsync(numLetra);
            if (d is null || !string.Equals(d.Cabecera.COD_CLASE_OPERACION?.Trim(), clase, StringComparison.OrdinalIgnoreCase)) return ApiResponse<LetraFicha>.Fail("La letra no existe.");
            return ApiResponse<LetraFicha>.Ok(d);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync)); return ApiResponse<LetraFicha>.Fail(ex.Message); }
    }

    public Task<ApiResponse<LetraGuardarResultado>> GuardarAsync(string clase, LetraGuardarDto dto, string codUsuario, string codEstacion)
        => Run(async () => new LetraGuardarResultado { NUM_LETRA = await _repo.GuardarAsync(clase, dto, codUsuario, codEstacion) }, nameof(GuardarAsync));

    public async Task<ApiResponse<LetraMovimientoResultado>> MovimientoAsync(string clase, decimal numLetra, LetraMovimientoDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var d = await _repo.GetByIdAsync(numLetra);
            if (d is null || !string.Equals(d.Cabecera.COD_CLASE_OPERACION?.Trim(), clase, StringComparison.OrdinalIgnoreCase)) return ApiResponse<LetraMovimientoResultado>.Fail("La letra no existe.");
            return ApiResponse<LetraMovimientoResultado>.Ok(await _repo.MovimientoAsync(numLetra, dto, codUsuario, codEstacion));
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(MovimientoAsync)); return ApiResponse<LetraMovimientoResultado>.Fail(ex.Message); }
    }

    private async Task<LetraFicha?> FichaDeLaClaseAsync(string clase, decimal numLetra)
    {
        var d = await _repo.GetByIdAsync(numLetra);
        return d is null || !string.Equals(d.Cabecera.COD_CLASE_OPERACION?.Trim(), clase, StringComparison.OrdinalIgnoreCase) ? null : d;
    }

    /// <summary>Anexa (o cambia el importe de) facturas de una letra girada o aceptada y devuelve la ficha al dia.</summary>
    public async Task<ApiResponse<LetraFicha>> AnexarAsync(string clase, decimal numLetra, List<LetraCanjeDto> documentos, string codUsuario, string codEstacion)
    {
        try
        {
            if (await FichaDeLaClaseAsync(clase, numLetra) is null) return ApiResponse<LetraFicha>.Fail("La letra no existe.");
            if (documentos is null || documentos.Count == 0) return ApiResponse<LetraFicha>.Fail("Elige al menos una factura.");
            await _repo.AnexarAsync(numLetra, documentos, codUsuario, codEstacion);
            return ApiResponse<LetraFicha>.Ok((await _repo.GetByIdAsync(numLetra))!);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(AnexarAsync)); return ApiResponse<LetraFicha>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<LetraFicha>> QuitarAsync(string clase, decimal numLetra, decimal numRegistro, string codUsuario, string codEstacion)
    {
        try
        {
            if (await FichaDeLaClaseAsync(clase, numLetra) is null) return ApiResponse<LetraFicha>.Fail("La letra no existe.");
            await _repo.QuitarAsync(numLetra, numRegistro, codUsuario, codEstacion);
            return ApiResponse<LetraFicha>.Ok((await _repo.GetByIdAsync(numLetra))!);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(QuitarAsync)); return ApiResponse<LetraFicha>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<LetraComprobante>>> DocumentosDisponiblesAsync(string clase, decimal codEntidad, string codMoneda, decimal numLetra)
    {
        try { var d = (await _repo.DocumentosDisponiblesAsync(clase, codEntidad, codMoneda, numLetra)).ToList(); return ApiResponse<IEnumerable<LetraComprobante>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DocumentosDisponiblesAsync)); return ApiResponse<IEnumerable<LetraComprobante>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<CajaBancoBusqueda>>> BuscarEntidadesAsync(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length < 2) return ApiResponse<IEnumerable<CajaBancoBusqueda>>.Ok(Array.Empty<CajaBancoBusqueda>());
        try { return ApiResponse<IEnumerable<CajaBancoBusqueda>>.Ok(await _repo.BuscarEntidadesAsync(texto)); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(BuscarEntidadesAsync)); return ApiResponse<IEnumerable<CajaBancoBusqueda>>.Fail(ex.Message); }
    }
}
