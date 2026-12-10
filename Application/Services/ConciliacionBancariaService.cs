using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Services;

public class ConciliacionBancariaService : IConciliacionBancariaService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(ConciliacionBancariaService);
    private readonly IConciliacionBancariaRepository _repo;
    private readonly ErrorLogService _log;
    public ConciliacionBancariaService(IConciliacionBancariaRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    private Task<ApiResponse<bool>> Accion(Func<Task> f, string metodo) => Run(async () => { await f(); return true; }, metodo);

    public Task<ApiResponse<ConciliacionCombos>> LoadcombosAsync() => Run(() => _repo.LoadcombosAsync(), nameof(LoadcombosAsync));

    public async Task<ApiResponse<IEnumerable<ExtractoLista>>> SearchExtractosAsync(ExtractoSearchDto dto)
    {
        try { var d = (await _repo.SearchExtractosAsync(dto)).ToList(); return ApiResponse<IEnumerable<ExtractoLista>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchExtractosAsync)); return ApiResponse<IEnumerable<ExtractoLista>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<ExtractoDocumento>> GetExtractoAsync(decimal numExtracto)
    {
        try { var d = await _repo.GetExtractoAsync(numExtracto); return d is null ? ApiResponse<ExtractoDocumento>.Fail("El extracto no existe.") : ApiResponse<ExtractoDocumento>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetExtractoAsync)); return ApiResponse<ExtractoDocumento>.Fail(ex.Message); }
    }

    public Task<ApiResponse<ExtractoCargarResultado>> CargarExtractoAsync(ExtractoCargarDto dto, string codUsuario, string codEstacion)
    {
        if (dto.LINEAS is null || dto.LINEAS.Count == 0) return Task.FromResult(ApiResponse<ExtractoCargarResultado>.Fail("El extracto no tiene lineas."));
        return Run(() => _repo.CargarExtractoAsync(dto, codUsuario, codEstacion), nameof(CargarExtractoAsync));
    }

    public Task<ApiResponse<bool>> AnularExtractoAsync(decimal numExtracto, ExtractoAnularDto dto, string codUsuario, string codEstacion)
        => Accion(() => _repo.AnularExtractoAsync(numExtracto, dto.DES_JUSTIFICACION ?? string.Empty, codUsuario, codEstacion), nameof(AnularExtractoAsync));

    public Task<ApiResponse<ConciliacionAutoResultado>> AutoAsync(decimal numExtracto, ConciliacionAutoDto dto, string codUsuario, string codEstacion)
        => Run(() => _repo.AutoAsync(numExtracto, dto.NUM_DIAS_TOLERANCIA, codUsuario, codEstacion), nameof(AutoAsync));

    public async Task<ApiResponse<IEnumerable<ConciliacionCandidato>>> CandidatosAsync(decimal numExtracto, int? numLinea, int dias)
    {
        try { var d = (await _repo.CandidatosAsync(numExtracto, numLinea, dias)).ToList(); return ApiResponse<IEnumerable<ConciliacionCandidato>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CandidatosAsync)); return ApiResponse<IEnumerable<ConciliacionCandidato>>.Fail(ex.Message); }
    }

    public Task<ApiResponse<int>> ManualAsync(decimal numExtracto, ConciliacionManualDto dto, string codUsuario, string codEstacion)
    {
        if (dto.NUM_LINEAS.Count == 0 || dto.NUM_OPERACIONES.Count == 0) return Task.FromResult(ApiResponse<int>.Fail("Elige al menos una linea del banco y una operacion de libros."));
        return Run(() => _repo.ManualAsync(numExtracto, dto, codUsuario, codEstacion), nameof(ManualAsync));
    }

    public Task<ApiResponse<ConciliacionAjusteResultado>> AjusteAsync(decimal numExtracto, ConciliacionAjusteDto dto, string codUsuario, string codEstacion)
        => Run(() => _repo.AjusteAsync(numExtracto, dto, codUsuario, codEstacion), nameof(AjusteAsync));

    public Task<ApiResponse<bool>> IgnorarAsync(decimal numExtracto, ConciliacionIgnorarDto dto) => Accion(() => _repo.IgnorarAsync(numExtracto, dto), nameof(IgnorarAsync));

    public Task<ApiResponse<ConciliacionResumen>> ResumenAsync(string codBanco, string numCuenta, DateTime? corte) => Run(() => _repo.ResumenAsync(codBanco, numCuenta, corte), nameof(ResumenAsync));

    public async Task<ApiResponse<IEnumerable<ConciliacionLista>>> SearchConciliacionesAsync(string? codBanco, string? numCuenta, string? codEstado)
    {
        try { var d = (await _repo.SearchConciliacionesAsync(codBanco, numCuenta, codEstado)).ToList(); return ApiResponse<IEnumerable<ConciliacionLista>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchConciliacionesAsync)); return ApiResponse<IEnumerable<ConciliacionLista>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<ConciliacionDocumento>> GetConciliacionAsync(decimal numConciliacion)
    {
        try { var d = await _repo.GetConciliacionAsync(numConciliacion); return d is null ? ApiResponse<ConciliacionDocumento>.Fail("La conciliacion no existe.") : ApiResponse<ConciliacionDocumento>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetConciliacionAsync)); return ApiResponse<ConciliacionDocumento>.Fail(ex.Message); }
    }

    public Task<ApiResponse<bool>> DesconciliarAsync(decimal numConciliacion, int numGrupo, string codUsuario, string codEstacion) => Accion(() => _repo.DesconciliarAsync(numConciliacion, numGrupo, codUsuario, codEstacion), nameof(DesconciliarAsync));
    public Task<ApiResponse<bool>> CerrarAsync(decimal numConciliacion, ConciliacionCerrarDto dto, string codUsuario, string codEstacion) => Accion(() => _repo.CerrarAsync(numConciliacion, dto, codUsuario, codEstacion), nameof(CerrarAsync));
    public Task<ApiResponse<bool>> ReabrirAsync(decimal numConciliacion, string codUsuario, string codEstacion) => Accion(() => _repo.ReabrirAsync(numConciliacion, codUsuario, codEstacion), nameof(ReabrirAsync));
}
