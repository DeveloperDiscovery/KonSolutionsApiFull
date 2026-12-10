using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class EntidadesTipoPrecioRepository : IEntidadesTipoPrecioRepository
{
    private readonly IDbConnectionFactory _db;
    public EntidadesTipoPrecioRepository(IDbConnectionFactory db) => _db = db;

    public async Task<int?> ObtenerAsync(decimal codEntidad)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<int?>("PROC_ESTANDAR_ENTIDADES_TIPO_PRECIO_SHOWBYID", new { COD_ENTIDAD = codEntidad }, commandType: CommandType.StoredProcedure);
    }

    public async Task AsignarAsync(decimal codEntidad, int? codTipoPrecio, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_ESTANDAR_ENTIDADES_TIPO_PRECIO_ASIGNAR", new { COD_ENTIDAD = codEntidad, COD_TIPO_PRECIO = codTipoPrecio, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }
}
