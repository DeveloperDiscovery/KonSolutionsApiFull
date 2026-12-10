using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Logistica;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Dashboard de consumo y reglas de perecibilidad (script 321). Los errores de negocio (THROW 5104x) vuelven como excepcion con su mensaje.</summary>
public class ConsumoDashboardRepository : IConsumoDashboardRepository
{
    private readonly IDbConnectionFactory _db;
    public ConsumoDashboardRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;

    public async Task<ConsumoDashboard> DashboardAsync(ConsumoFiltro f)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_ALMACEN_CONSUMO_DASHBOARD", new
        {
            COD_SUCURSAL = f.CodSucursal, COD_ALMACEN = f.CodAlmacen, FEC_DESDE = f.Desde?.Date, FEC_HASTA = f.Hasta?.Date, COD_TURNO = f.CodTurno,
            HOR_DESDE = f.HorDesde, HOR_HASTA = f.HorHasta, COD_TIPO = f.CodTipo, COD_GRUPO_PRODUCTO = f.CodGrupo, COD_FAMILIA_PRODUCTO = f.CodFamilia, COD_SUB_FAMILIA_PRODUCTO = f.CodSubFamilia,
            SOLO_PERECIBLES = f.SoloPerecibles, INCLUIR_OTROS = f.IncluirOtros, DIAS_BASE = f.DiasBase, DIAS_CUBRIR = f.DiasCubrir, MISMO_DIA_SEMANA = f.MismoDiaSemana
        }, commandType: SP);
        return new ConsumoDashboard
        {
            Kpis = (await g.ReadAsync<ConsumoKpi>()).ToList(), Resumen = await g.ReadFirstAsync<ConsumoResumen>(), DiasTurnos = (await g.ReadAsync<ConsumoDiaTurno>()).ToList(),
            Horas = (await g.ReadAsync<ConsumoHora>()).ToList(), Top = (await g.ReadAsync<ConsumoTop>()).ToList(), Proyeccion = (await g.ReadAsync<ConsumoProyeccion>()).ToList(),
            Turnos = (await g.ReadAsync<ConsumoTurno>()).ToList()
        };
    }

    public async Task<List<Perecibilidad>> PerecibilidadAsync()
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<Perecibilidad>("PROC_ESTANDAR_PERECIBILIDAD_SHOWALL", commandType: SP)).ToList();
    }

    public async Task<List<PerecibilidadClasificacion>> ClasificacionesAsync()
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<PerecibilidadClasificacion>("PROC_ESTANDAR_PERECIBILIDAD_CLASIFICACIONES", commandType: SP)).ToList();
    }

    public async Task<int> PerecibilidadGuardarAsync(PerecibilidadGuardarDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { d.COD_NIVEL, d.COD_GRUPO_PRODUCTO, d.COD_FAMILIA_PRODUCTO, d.COD_SUB_FAMILIA_PRODUCTO, d.COD_PRODUCTO, d.FLG_PERECIBLE, d.NUM_DIAS_VIDA_UTIL, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_PERECIBILIDAD", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_ESTANDAR_PERECIBILIDAD_GUARDAR", p, commandType: SP);
        return p.Get<int>("NUM_PERECIBILIDAD");
    }

    public async Task PerecibilidadEliminarAsync(int numPerecibilidad)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_ESTANDAR_PERECIBILIDAD_DELETE", new { NUM_PERECIBILIDAD = numPerecibilidad }, commandType: SP);
    }
}
