using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Registro Comercial por matrices (script 372): estructura heredada por grupo / familia / sub familia y resolución de productos.</summary>
public class RegistroComercialRepository : IRegistroComercialRepository
{
    private readonly IDbConnectionFactory _db;
    public RegistroComercialRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;

    public async Task<RcEstructura> EstructuraAsync(string grupo, string? familia, string? sub)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_REGISTRO_COMERCIAL_ESTRUCTURA", new { COD_GRUPO_PRODUCTO = grupo, COD_FAMILIA_PRODUCTO = familia, COD_SUB_FAMILIA_PRODUCTO = sub }, commandType: SP);
        var e = await g.ReadFirstOrDefaultAsync<RcEstructura>() ?? new RcEstructura();
        e.ESPECIFICACIONES = (await g.ReadAsync<RcEspecificacion>()).ToList();
        return e;
    }

    public async Task<List<RcCeldaResuelta>> ResolverAsync(RcResolverDto dto)
    {
        using var conn = _db.CreateConnection();
        var celdas = JsonSerializer.Serialize(dto.CELDAS);
        return (await conn.QueryAsync<RcCeldaResuelta>("PROC_COMERCIAL_REGISTRO_COMERCIAL_RESOLVER", new { dto.COD_GRUPO_PRODUCTO, dto.COD_FAMILIA_PRODUCTO, dto.COD_SUB_FAMILIA_PRODUCTO, CELDAS = celdas }, commandType: SP)).ToList();
    }

    /// <summary>Pedido programado: crea (o reutiliza) en ESTANDAR.PRODUCTOS un producto por celda con sus especificaciones, en una transacción.</summary>
    public async Task<List<RcCeldaResuelta>> CrearProductosAsync(RcResolverDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var celdas = JsonSerializer.Serialize(dto.CELDAS);
        return (await conn.QueryAsync<RcCeldaResuelta>("PROC_COMERCIAL_REGISTRO_COMERCIAL_PRODUCTOS_CREAR", new { dto.COD_GRUPO_PRODUCTO, dto.COD_FAMILIA_PRODUCTO, dto.COD_SUB_FAMILIA_PRODUCTO, CELDAS = celdas, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP)).ToList();
    }

    /// <summary>Las líneas de un pedido o cotización con los valores de especificación que arman su matriz.</summary>
    public async Task<RcPedidoMatriz> PedidoAsync(string clase, string tipo, decimal num)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_REGISTRO_COMERCIAL_PEDIDO", new { COD_CLASE_OPERACION = clase, COD_TIPO_OPERACION = tipo, NUM_PEDIDO_COMERCIAL = num }, commandType: SP);
        return new RcPedidoMatriz { LINEAS = (await g.ReadAsync<RcPedidoLinea>()).ToList(), VALORES = (await g.ReadAsync<RcPedidoValor>()).ToList() };
    }
}
