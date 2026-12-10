using KonSolutionsApi.Common;

namespace KonSolutionsApi.Application.Interfaces;

/// <summary>Tipo de precio con el que se trabaja con la entidad (ESTANDAR.ENTIDADES.COD_TIPO_PRECIO, script 371).</summary>
public interface IEntidadesTipoPrecioRepository
{
    Task<int?> ObtenerAsync(decimal codEntidad);
    Task AsignarAsync(decimal codEntidad, int? codTipoPrecio, string codUsuario, string codEstacion);
}
public interface IEntidadesTipoPrecioService
{
    Task<ApiResponse<int?>> ObtenerAsync(decimal codEntidad);
    Task<ApiResponse<bool>> AsignarAsync(decimal codEntidad, int? codTipoPrecio, string codUsuario, string codEstacion);
}
