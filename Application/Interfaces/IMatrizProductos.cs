using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.Application.Interfaces;

public interface IMatrizProductosRepository
{
    Task<IEnumerable<MatrizProductoFila>> ListarAsync(string nivel);
    Task<MatrizProductosGuardado> GuardarAsync(string nivel, IEnumerable<MatrizProductoFila> filas, string codUsuario, string codEstacion);
}

public interface IMatrizProductosService
{
    Task<ApiResponse<IEnumerable<MatrizProductoFila>>> ListarAsync(string nivel);
    Task<ApiResponse<MatrizProductosGuardado>> GuardarAsync(MatrizProductosGuardarDto dto, string codUsuario, string codEstacion);
}
