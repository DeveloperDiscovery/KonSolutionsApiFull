using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.Application.Services;

public class EmpresasService : IEmpresasService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(EmpresasService);
    private readonly IEmpresasRepository _repo;
    private readonly ErrorLogService _log;
    public EmpresasService(IEmpresasRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<Empresas>>> GetAllAsync()
    {
        try { var d = (await _repo.ShowallAsync()).ToList();
              return ApiResponse<IEnumerable<Empresas>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetAllAsync));
              return ApiResponse<IEnumerable<Empresas>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<Empresas>> GetByIdAsync(string COD_EMPRESA)
    {
        try { var d = await _repo.ShowbyidAsync(COD_EMPRESA);
              return d is null ? ApiResponse<Empresas>.Fail("No encontrado.") : ApiResponse<Empresas>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync));
              return ApiResponse<Empresas>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync()
    {
        try { return ApiResponse<IEnumerable<ComboboxItem>>.Ok(await _repo.ShowcomboxAsync()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetComboboxAsync));
              return ApiResponse<IEnumerable<ComboboxItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<Empresas>>> SearchAsync(EmpresasSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList();
              return ApiResponse<IEnumerable<Empresas>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync));
              return ApiResponse<IEnumerable<Empresas>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> InsertAsync(EmpresasInsertDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.InsertAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro guardado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> UpdateAsync(EmpresasUpdateDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.UpdateAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro modificado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(UpdateAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> DeleteAsync(string COD_EMPRESA)
    {
        try { var r = await _repo.DeleteAsync(COD_EMPRESA);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Registro eliminado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }
}

public class EmpresasDominiosCorreoService : IEmpresasDominiosCorreoService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(EmpresasDominiosCorreoService);
    private readonly IEmpresasDominiosCorreoRepository _repo;
    private readonly ErrorLogService _log;
    public EmpresasDominiosCorreoService(IEmpresasDominiosCorreoRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<EmpresasDominiosCorreo>>> GetByEmpresaAsync(string COD_EMPRESA)
    {
        try { var d = (await _repo.ShowbyempresaAsync(COD_EMPRESA)).ToList();
              return ApiResponse<IEnumerable<EmpresasDominiosCorreo>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByEmpresaAsync));
              return ApiResponse<IEnumerable<EmpresasDominiosCorreo>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> InsertAsync(EmpresasDominiosCorreoInsertDto dto)
    {
        try { var r = await _repo.InsertAsync(dto);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Dominio agregado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> DeleteAsync(int COD_EMPRESA_DOMINIO)
    {
        try { var r = await _repo.DeleteAsync(COD_EMPRESA_DOMINIO);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Dominio eliminado."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }
}
