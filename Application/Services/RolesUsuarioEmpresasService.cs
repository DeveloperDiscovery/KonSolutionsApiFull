using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Seguridad;

namespace KonSolutionsApi.Application.Services;

public class RolesUsuarioEmpresasService : IRolesUsuarioEmpresasService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(RolesUsuarioEmpresasService);
    private readonly IRolesUsuarioEmpresasRepository _repo;
    private readonly ErrorLogService _log;
    public RolesUsuarioEmpresasService(IRolesUsuarioEmpresasRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    public async Task<ApiResponse<IEnumerable<RolesUsuarioEmpresas>>> GetByRolAsync(string codRol)
    {
        try { var d = (await _repo.ShowByRolAsync(codRol)).ToList();
              return ApiResponse<IEnumerable<RolesUsuarioEmpresas>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByRolAsync));
              return ApiResponse<IEnumerable<RolesUsuarioEmpresas>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<RolesUsuarioEmpresas>> GetByIdAsync(string COD_ROL_USUARIO, string COD_EMPRESA)
    {
        try { var d = await _repo.ShowbyidAsync(COD_ROL_USUARIO, COD_EMPRESA);
              return d is null ? ApiResponse<RolesUsuarioEmpresas>.Fail("No encontrado.") : ApiResponse<RolesUsuarioEmpresas>.Ok(d); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GetByIdAsync));
              return ApiResponse<RolesUsuarioEmpresas>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<RolesUsuarioEmpresas>>> SearchAsync(RolesUsuarioEmpresasSearchDto dto)
    {
        try { var d = (await _repo.SearchAsync(dto)).ToList();
              return ApiResponse<IEnumerable<RolesUsuarioEmpresas>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(SearchAsync));
              return ApiResponse<IEnumerable<RolesUsuarioEmpresas>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> InsertAsync(RolesUsuarioEmpresasInsertDto dto, string codUsuario, string codEstacion)
    {
        try { var r = await _repo.InsertAsync(dto, codUsuario, codEstacion);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Empresa asignada al rol."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(InsertAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<WriteResult>> DeleteAsync(string COD_ROL_USUARIO, string COD_EMPRESA)
    {
        try { var r = await _repo.DeleteAsync(COD_ROL_USUARIO, COD_EMPRESA);
              return ApiResponse<WriteResult>.FromWriteResult(r, "Empresa quitada del rol."); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeleteAsync));
              return ApiResponse<WriteResult>.Fail(ex.Message); }
    }
}
