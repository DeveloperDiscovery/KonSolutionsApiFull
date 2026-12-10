using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.Application.Interfaces;

public interface IConceptosFinancierosRepository
{
    Task<List<TipoConceptoFinanciero>> TiposAsync(string? search);
    Task<TipoConceptoFinanciero?> TipoAsync(string cod);
    Task<List<ComboboxItem>> TiposComboboxAsync();
    Task<WriteResult> TipoGuardarAsync(TipoConceptoFinancieroDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> TipoEliminarAsync(string cod);
    Task<List<ConceptoFinanciero>> ConceptosAsync(string tipo);
    Task<ConceptoFinanciero?> ConceptoAsync(string tipo, string cod);
    Task<WriteResult> ConceptoGuardarAsync(ConceptoFinancieroDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> ConceptoEliminarAsync(string tipo, string cod);
}
public interface IConceptosFinancierosService
{
    Task<ApiResponse<List<TipoConceptoFinanciero>>> TiposAsync(string? search);
    Task<ApiResponse<TipoConceptoFinanciero>> TipoAsync(string cod);
    Task<ApiResponse<List<ComboboxItem>>> TiposComboboxAsync();
    Task<ApiResponse<WriteResult>> TipoGuardarAsync(TipoConceptoFinancieroDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> TipoEliminarAsync(string cod);
    Task<ApiResponse<List<ConceptoFinanciero>>> ConceptosAsync(string tipo);
    Task<ApiResponse<ConceptoFinanciero>> ConceptoAsync(string tipo, string cod);
    Task<ApiResponse<WriteResult>> ConceptoGuardarAsync(ConceptoFinancieroDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> ConceptoEliminarAsync(string tipo, string cod);
}
