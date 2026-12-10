using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Especificaciones técnicas de una purchase order (script 382).</summary>
public class PoEspecificacionesRepository : IPoEspecificacionesRepository
{
    private readonly IDbConnectionFactory _db;
    public PoEspecificacionesRepository(IDbConnectionFactory db) => _db = db;

    public async Task<List<PoEspecificacion>> ShowallAsync(decimal codEntidad, string numPurchaseOrder)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<PoEspecificacion>("PROC_COMERCIAL_ENTIDADES_PURCHARSE_ORDERS_ESPECIFICACIONES_TECNICAS_SHOWALL", new { COD_ENTIDAD = codEntidad, NUM_PURCHASE_ORDER = numPurchaseOrder }, commandType: CommandType.StoredProcedure)).ToList();
    }

    public async Task SetAsync(PoEspecificacionesSetDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_ENTIDADES_PURCHARSE_ORDERS_ESPECIFICACIONES_TECNICAS_SET",
            new { dto.COD_ENTIDAD, dto.NUM_PURCHASE_ORDER, ITEMS = JsonSerializer.Serialize(dto.ITEMS), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }
}
