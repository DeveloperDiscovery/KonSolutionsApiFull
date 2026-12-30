using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.Application.Interfaces;

public interface IEmpresasRepository
{
    Task<IEnumerable<Empresas>> ShowallAsync();
    Task<Empresas?> ShowbyidAsync(string COD_EMPRESA);
    Task<IEnumerable<ComboboxItem>> ShowcomboxAsync();
    Task<IEnumerable<Empresas>> SearchAsync(EmpresasSearchDto dto);
    Task<WriteResult> InsertAsync(EmpresasInsertDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> UpdateAsync(EmpresasUpdateDto dto, string codUsuario, string codEstacion);
    Task<WriteResult> DeleteAsync(string COD_EMPRESA);
}

public interface IEmpresasService
{
    Task<ApiResponse<IEnumerable<Empresas>>> GetAllAsync();
    Task<ApiResponse<Empresas>> GetByIdAsync(string COD_EMPRESA);
    Task<ApiResponse<IEnumerable<ComboboxItem>>> GetComboboxAsync();
    Task<ApiResponse<IEnumerable<Empresas>>> SearchAsync(EmpresasSearchDto dto);
    Task<ApiResponse<WriteResult>> InsertAsync(EmpresasInsertDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> UpdateAsync(EmpresasUpdateDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<WriteResult>> DeleteAsync(string COD_EMPRESA);
}

public interface IEmpresasDominiosCorreoRepository
{
    Task<IEnumerable<EmpresasDominiosCorreo>> ShowbyempresaAsync(string COD_EMPRESA);
    Task<WriteResult> InsertAsync(EmpresasDominiosCorreoInsertDto dto);
    Task<WriteResult> DeleteAsync(int COD_EMPRESA_DOMINIO);
}

public interface IEmpresasDominiosCorreoService
{
    Task<ApiResponse<IEnumerable<EmpresasDominiosCorreo>>> GetByEmpresaAsync(string COD_EMPRESA);
    Task<ApiResponse<WriteResult>> InsertAsync(EmpresasDominiosCorreoInsertDto dto);
    Task<ApiResponse<WriteResult>> DeleteAsync(int COD_EMPRESA_DOMINIO);
}
