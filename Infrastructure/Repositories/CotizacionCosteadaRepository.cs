using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Cotización individual (costeada) de una prenda de exportación (script 369).</summary>
public class CotizacionCosteadaRepository : ICotizacionCosteadaRepository
{
    private readonly IDbConnectionFactory _db;
    public CotizacionCosteadaRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;

    public async Task<CotCostCombos> CombosAsync()
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_COTIZACION_COSTEADA_COMBOS", commandType: SP);
        return new CotCostCombos { Clientes = (await g.ReadAsync<ComboboxItem>()).ToList(), Monedas = (await g.ReadAsync<ComboboxItem>()).ToList(), Incoterms = (await g.ReadAsync<ComboboxItem>()).ToList(),
            Agrupadores = (await g.ReadAsync<ComboboxItem>()).ToList(), Productos = (await g.ReadAsync<ComboboxItem>()).ToList(),
            Disenos = (await g.ReadAsync<ComboboxItem>()).ToList(), Versiones = (await g.ReadAsync<ComboboxItem>()).ToList(), Temporadas = (await g.ReadAsync<ComboboxItem>()).ToList(), Colecciones = (await g.ReadAsync<ComboboxItem>()).ToList() };
    }

    public async Task<List<CotCostListado>> ListarAsync()
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<CotCostListado>("PROC_COMERCIAL_COTIZACION_COSTEADA_LISTAR", commandType: SP)).ToList();
    }

    public async Task<CotCostFicha?> ObtenerAsync(int num)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_COTIZACION_COSTEADA_OBTENER", new { NUM_COTIZACION_COSTEADA = num }, commandType: SP);
        var f = await g.ReadFirstOrDefaultAsync<CotCostFicha>(); if (f is null) return null;
        f.DETALLE = (await g.ReadAsync<CotCostLinea>()).ToList();
        return f;
    }

    public async Task<int> GuardarAsync(CotCostFicha ficha, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var json = JsonSerializer.Serialize(ficha);
        var p = new DynamicParameters(new { JSON = json, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_COTIZACION_COSTEADA", dbType: DbType.Int32, direction: ParameterDirection.InputOutput, value: ficha.NUM_COTIZACION_COSTEADA);
        await conn.ExecuteAsync("PROC_COMERCIAL_COTIZACION_COSTEADA_GUARDAR", p, commandType: SP);
        var num = p.Get<int>("NUM_COTIZACION_COSTEADA");
        // origen (producto o diseño/versión) y temporada con colección (script 383)
        await conn.ExecuteAsync("PROC_COMERCIAL_COTIZACION_COSTEADA_ORIGEN_GUARDAR", new { NUM_COTIZACION_COSTEADA = num, ficha.COD_DISENO, ficha.NUM_VERSION, ficha.NUM_TEMPORADA, ficha.NUM_COLECCION, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
        return num;
    }

    public async Task CambiarEstadoAsync(int num, string alias, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_COTIZACION_COSTEADA_ESTADO", new { NUM_COTIZACION_COSTEADA = num, COD_ESTADO_ALIAS = alias, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }
}
