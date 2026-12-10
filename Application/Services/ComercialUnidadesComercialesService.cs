using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class ComercialUnidadesComercialesService : IComercialUnidadesComercialesService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(ComercialUnidadesComercialesService);
    private readonly IComercialUnidadesComercialesRepository _repo;
    private readonly ErrorLogService _log;
    public ComercialUnidadesComercialesService(IComercialUnidadesComercialesRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<ComercialUnidadesComerciales>>> GetAllAsync()
    {
        try { var d = (await _repo.ShowallAsync()).ToList();
              return ApiResponse<IEnumerable<ComercialUnidadesComerciales>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetAllAsync));
              return ApiResponse<IEnumerable<ComercialUnidadesComerciales>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<ComercialUnidadesComerciales>> GetByIdAsync(short NUM_UNIDAD_COMERCIAL)
    {
        try { var d = await _repo.ShowbyidAsync(NUM_UNIDAD_COMERCIAL);
              return d is null ? ApiResponse<ComercialUnidadesComerciales>.Fail("No encontrado.") : ApiResponse<ComercialUnidadesComerciales>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync));
              return ApiResponse<ComercialUnidadesComerciales>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync()
    {
        try { return ApiResponse<IEnumerable<ComboboxItem>>.Ok(await _repo.ShowcomboxAsync()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetComboboxAsync));
              return ApiResponse<IEnumerable<ComboboxItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComercialUnidadesComerciales>>> SearchAsync(ComercialUnidadesComercialesSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList();
              return ApiResponse<IEnumerable<ComercialUnidadesComerciales>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync));
              return ApiResponse<IEnumerable<ComercialUnidadesComerciales>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComercialUnidadesComerciales>>> PorZonaAsync(string COD_SUCURSAL, string COD_ZONIFICACION)
    {
        try { var d = (await _repo.PorZonaAsync(COD_SUCURSAL, COD_ZONIFICACION)).ToList();
              return ApiResponse<IEnumerable<ComercialUnidadesComerciales>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(PorZonaAsync));
              return ApiResponse<IEnumerable<ComercialUnidadesComerciales>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> InsertAsync(ComercialUnidadesComercialesInsertDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.InsertAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro guardado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> UpdateAsync(ComercialUnidadesComercialesUpdateDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.UpdateAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro actualizado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(UpdateAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> UbicarAsync(ComercialUnidadesComercialesUbicarDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.UbicarAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Ubicación guardada."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(UbicarAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> DeleteAsync(short NUM_UNIDAD_COMERCIAL)
    {
        try { var r = await _repo.DeleteAsync(NUM_UNIDAD_COMERCIAL);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro eliminado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<string>> ZonaPlanoAsync(string COD_SUCURSAL, string COD_ZONIFICACION)
    {
        try { var d = await _repo.ZonaPlanoAsync(COD_SUCURSAL, COD_ZONIFICACION);
              return string.IsNullOrWhiteSpace(d) ? ApiResponse<string>.Fail("No encontrado.") : ApiResponse<string>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ZonaPlanoAsync));
              return ApiResponse<string>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<ComercialLockerConfig>> LockerAsync(short NUM_UNIDAD_COMERCIAL)
    {
        try { var d = await _repo.LockerAsync(NUM_UNIDAD_COMERCIAL);
              return d is null ? ApiResponse<ComercialLockerConfig>.Fail("No encontrado.") : ApiResponse<ComercialLockerConfig>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(LockerAsync));
              return ApiResponse<ComercialLockerConfig>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComercialSubUnidad>>> CasillerosAsync(short NUM_UNIDAD_COMERCIAL)
    {
        try { var d = (await _repo.CasillerosAsync(NUM_UNIDAD_COMERCIAL)).ToList();
              return ApiResponse<IEnumerable<ComercialSubUnidad>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CasillerosAsync));
              return ApiResponse<IEnumerable<ComercialSubUnidad>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> GenerarCasillerosAsync(ComercialLockerGenerarDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.GenerarCasillerosAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Casilleros generados."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GenerarCasillerosAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> ActualizarSubUnidadAsync(ComercialSubUnidadUpdateDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.ActualizarSubUnidadAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Sub unidad actualizada."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ActualizarSubUnidadAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> QuitarCasillerosAsync(short NUM_UNIDAD_COMERCIAL, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.QuitarCasillerosAsync(NUM_UNIDAD_COMERCIAL, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Casilleros eliminados."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(QuitarCasillerosAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }
}
