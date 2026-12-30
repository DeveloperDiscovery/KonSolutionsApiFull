using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Seguridad;

namespace KonSolutionsApi.Application.Interfaces;

public interface IRolesUsuarioEmpresasRepository
{
    Task<IEnumerable<RolesUsuarioEmpresas>> ShowByRolAsync(string codRol);
    Task<RolesUsuarioEmpresas?> ShowbyidAsync(string COD_ROL_USUARIO, string COD_EMPRESA);
    Task<IEnumerable<RolesUsuarioEmpresas>> SearchAsync(RolesUsuarioEmpresasSearchDto dto);
    Task<WriteResult> InsertAsync(RolesUsuarioEmpresasInsertDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> DeleteAsync(string COD_ROL_USUARIO, string COD_EMPRESA);
}

public interface IRolesUsuarioEmpresasService
{
    Task<ApiResponse<IEnumerable<RolesUsuarioEmpresas>>> GetByRolAsync(string codRol);
    Task<ApiResponse<RolesUsuarioEmpresas>> GetByIdAsync(string COD_ROL_USUARIO, string COD_EMPRESA);
    Task<ApiResponse<IEnumerable<RolesUsuarioEmpresas>>> SearchAsync(RolesUsuarioEmpresasSearchDto dto);
    Task<ApiResponse<WriteResult>> InsertAsync(RolesUsuarioEmpresasInsertDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> DeleteAsync(string COD_ROL_USUARIO, string COD_EMPRESA);
}
