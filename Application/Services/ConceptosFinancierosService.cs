using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Services;

public class ConceptosFinancierosService : IConceptosFinancierosService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(ConceptosFinancierosService);
    private readonly IConceptosFinancierosRepository _repo;
    private readonly ErrorLogService _log;
    public ConceptosFinancierosService(IConceptosFinancierosRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }
    private async Task<ApiResponse<WriteResult>> Escribir(Func<Task<WriteResult>> f, string ok, string metodo)
    {
        try { return ApiResponse<WriteResult>.FromWriteResult(await f(), ok); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public Task<ApiResponse<List<TipoConceptoFinanciero>>> TiposAsync(string? search) => Run(() => _repo.TiposAsync(search), nameof(TiposAsync));
    public async Task<ApiResponse<TipoConceptoFinanciero>> TipoAsync(string cod)
    {
        var r = await Run(() => _repo.TipoAsync(cod), nameof(TipoAsync));
        return r.Success && r.Data is null ? ApiResponse<TipoConceptoFinanciero>.Fail("No encontrado.") : r!;
    }
    public Task<ApiResponse<List<KonSolutionsApi.Common.ComboboxItem>>> TiposComboboxAsync() => Run(() => _repo.TiposComboboxAsync(), nameof(TiposComboboxAsync));
    public Task<ApiResponse<WriteResult>> TipoGuardarAsync(TipoConceptoFinancieroDto dto, string codUsuario, string codEstacion) => Escribir(() => _repo.TipoGuardarAsync(dto, codUsuario, codEstacion), "Registro guardado.", nameof(TipoGuardarAsync));
    public Task<ApiResponse<WriteResult>> TipoEliminarAsync(string cod) => Escribir(() => _repo.TipoEliminarAsync(cod), "Registro eliminado.", nameof(TipoEliminarAsync));
    public Task<ApiResponse<List<ConceptoFinanciero>>> ConceptosAsync(string tipo) => Run(() => _repo.ConceptosAsync(tipo), nameof(ConceptosAsync));
    public async Task<ApiResponse<ConceptoFinanciero>> ConceptoAsync(string tipo, string cod)
    {
        var r = await Run(() => _repo.ConceptoAsync(tipo, cod), nameof(ConceptoAsync));
        return r.Success && r.Data is null ? ApiResponse<ConceptoFinanciero>.Fail("No encontrado.") : r!;
    }
    public Task<ApiResponse<WriteResult>> ConceptoGuardarAsync(ConceptoFinancieroDto dto, string codUsuario, string codEstacion) => Escribir(() => _repo.ConceptoGuardarAsync(dto, codUsuario, codEstacion), "Registro guardado.", nameof(ConceptoGuardarAsync));
    public Task<ApiResponse<WriteResult>> ConceptoEliminarAsync(string tipo, string cod) => Escribir(() => _repo.ConceptoEliminarAsync(tipo, cod), "Registro eliminado.", nameof(ConceptoEliminarAsync));
}
