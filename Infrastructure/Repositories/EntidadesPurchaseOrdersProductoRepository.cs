using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Grupo / familia / sub familia de las Purchase Orders (script 379).</summary>
public class EntidadesPurchaseOrdersProductoRepository : IEntidadesPurchaseOrdersProductoRepository
{
    private readonly IDbConnectionFactory _db;
    public EntidadesPurchaseOrdersProductoRepository(IDbConnectionFactory db) => _db = db;

    public async Task<List<EntidadesPurchaseOrdersProducto>> ShowallAsync(decimal codEntidad)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<EntidadesPurchaseOrdersProducto>("PROC_COMERCIAL_ENTIDADES_PURCHARSE_ORDERS_PRODUCTO_SHOWALL", new { COD_ENTIDAD = codEntidad }, commandType: CommandType.StoredProcedure)).ToList();
    }

    public async Task SetAsync(EntidadesPurchaseOrdersProducto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_ENTIDADES_PURCHARSE_ORDERS_PRODUCTO_SET",
            new { dto.COD_ENTIDAD, dto.NUM_PURCHASE_ORDER, dto.COD_GRUPO_PRODUCTO, dto.COD_FAMILIA_PRODUCTO, dto.COD_SUB_FAMILIA_PRODUCTO, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }
}
