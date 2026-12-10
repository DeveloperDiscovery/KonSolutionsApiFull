using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Finanzas;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Conciliacion bancaria sobre los SP del script 220. Los errores de negocio (THROW) vuelven como excepcion con su mensaje.</summary>
public class ConciliacionBancariaRepository : IConciliacionBancariaRepository
{
    private readonly IDbConnectionFactory _db;
    public ConciliacionBancariaRepository(IDbConnectionFactory db) => _db = db;
    private static string? Nulo(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    private const CommandType SP = CommandType.StoredProcedure;

    public async Task<ConciliacionCombos> LoadcombosAsync()
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_EXTRACTO_LOADCOMBOS", commandType: SP);
        return new ConciliacionCombos
        {
            CUENTAS = (await g.ReadAsync<ConciliacionCuenta>()).ToList(),
            FORMATOS = (await g.ReadAsync<ConciliacionFormato>()).ToList(),
            TIPOS_AJUSTE = (await g.ReadAsync<ConciliacionTipoAjuste>()).ToList()
        };
    }

    public async Task<IEnumerable<ExtractoLista>> SearchExtractosAsync(ExtractoSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ExtractoLista>("PROC_FINANZAS_EXTRACTO_SEARCH",
            new { COD_BANCO = Nulo(dto.COD_BANCO), NUM_CUENTA_BANCARIA = Nulo(dto.NUM_CUENTA_BANCARIA), FEC_DESDE = dto.FEC_DESDE?.Date, FEC_HASTA = dto.FEC_HASTA?.Date, COD_ESTADO = Nulo(dto.COD_ESTADO) }, commandType: SP);
    }

    public async Task<ExtractoDocumento?> GetExtractoAsync(decimal numExtracto)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_EXTRACTO_SHOWBYID", new { NUM_EXTRACTO = numExtracto }, commandType: SP);
        var cab = (await g.ReadAsync<ExtractoCabecera>()).FirstOrDefault();
        if (cab is null) return null;
        return new ExtractoDocumento { Cabecera = cab, Lineas = (await g.ReadAsync<ExtractoLinea>()).ToList() };
    }

    public async Task<ExtractoCargarResultado> CargarExtractoAsync(ExtractoCargarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var lineas = JsonSerializer.Serialize(dto.LINEAS.Select(l => new
        {
            FEC_MOVIMIENTO = l.FEC_MOVIMIENTO?.ToString("yyyy-MM-dd"), FEC_VALOR = l.FEC_VALOR?.ToString("yyyy-MM-dd"), l.DES_GLOSA, l.NUM_OPERACION_BANCARIA, l.VAL_CARGO, l.VAL_ABONO, l.VAL_SALDO
        }));
        return await conn.QuerySingleAsync<ExtractoCargarResultado>("PROC_FINANZAS_EXTRACTO_CARGAR", new
        {
            COD_BANCO = Nulo(dto.COD_BANCO), NUM_CUENTA_BANCARIA = Nulo(dto.NUM_CUENTA_BANCARIA), dto.COD_FORMATO, NOM_ARCHIVO = Nulo(dto.NOM_ARCHIVO), COD_HASH_ARCHIVO = Nulo(dto.COD_HASH_ARCHIVO),
            dto.VAL_SALDO_INICIAL, dto.VAL_SALDO_FINAL, LINEAS = lineas, DES_OBSERVACION = Nulo(dto.DES_OBSERVACION), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, MOSTRAR = true
        }, commandType: SP);
    }

    public async Task AnularExtractoAsync(decimal numExtracto, string justificacion, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_EXTRACTO_ANULAR", new { NUM_EXTRACTO = numExtracto, DES_JUSTIFICACION = justificacion, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<ConciliacionAutoResultado> AutoAsync(decimal numExtracto, int dias, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QuerySingleAsync<ConciliacionAutoResultado>("PROC_FINANZAS_CONCILIACION_AUTO",
            new { NUM_EXTRACTO = numExtracto, NUM_DIAS_TOLERANCIA = dias, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<IEnumerable<ConciliacionCandidato>> CandidatosAsync(decimal numExtracto, int? numLinea, int dias)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ConciliacionCandidato>("PROC_FINANZAS_CONCILIACION_CANDIDATOS", new { NUM_EXTRACTO = numExtracto, NUM_LINEA = numLinea, NUM_DIAS_TOLERANCIA = dias }, commandType: SP);
    }

    public async Task<int> ManualAsync(decimal numExtracto, ConciliacionManualDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QuerySingleAsync<int>("PROC_FINANZAS_CONCILIACION_MANUAL", new
        {
            NUM_EXTRACTO = numExtracto,
            LINEAS = JsonSerializer.Serialize(dto.NUM_LINEAS.Select(n => new { NUM_LINEA = n })),
            OPERACIONES = JsonSerializer.Serialize(dto.NUM_OPERACIONES.Select(n => new { NUM_OPERACION = n })),
            COD_USUARIO = codUsuario, COD_ESTACION = codEstacion
        }, commandType: SP);
    }

    public async Task<ConciliacionAjusteResultado> AjusteAsync(decimal numExtracto, ConciliacionAjusteDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QuerySingleAsync<ConciliacionAjusteResultado>("PROC_FINANZAS_CONCILIACION_AJUSTE", new
        {
            NUM_EXTRACTO = numExtracto, dto.NUM_LINEA, COD_TIPO_OPERACION = Nulo(dto.COD_TIPO_OPERACION), DES_OBSERVACION = Nulo(dto.DES_OBSERVACION), dto.COD_ENTIDAD, dto.NUM_OPERACION_BANCARIA,
            COD_USUARIO = codUsuario, COD_ESTACION = codEstacion
        }, commandType: SP);
    }

    public async Task IgnorarAsync(decimal numExtracto, ConciliacionIgnorarDto dto)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_CONCILIACION_IGNORAR", new { NUM_EXTRACTO = numExtracto, dto.NUM_LINEA, FLG_IGNORAR = dto.FLG_IGNORAR, DES_MOTIVO = Nulo(dto.DES_MOTIVO) }, commandType: SP);
    }

    public async Task<ConciliacionResumen> ResumenAsync(string codBanco, string numCuenta, DateTime? corte)
    {
        using var conn = _db.CreateConnection();
        return await conn.QuerySingleAsync<ConciliacionResumen>("PROC_FINANZAS_CONCILIACION_RESUMEN", new { COD_BANCO = codBanco, NUM_CUENTA_BANCARIA = numCuenta, FEC_CORTE = corte?.Date }, commandType: SP);
    }

    public async Task<IEnumerable<ConciliacionLista>> SearchConciliacionesAsync(string? codBanco, string? numCuenta, string? codEstado)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ConciliacionLista>("PROC_FINANZAS_CONCILIACION_SEARCH", new { COD_BANCO = Nulo(codBanco), NUM_CUENTA_BANCARIA = Nulo(numCuenta), COD_ESTADO = Nulo(codEstado) }, commandType: SP);
    }

    public async Task<ConciliacionDocumento?> GetConciliacionAsync(decimal numConciliacion)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_CONCILIACION_SHOWBYID", new { NUM_CONCILIACION = numConciliacion }, commandType: SP);
        var cab = (await g.ReadAsync<ConciliacionCabecera>()).FirstOrDefault();
        if (cab is null) return null;
        return new ConciliacionDocumento { Cabecera = cab, Detalle = (await g.ReadAsync<ConciliacionGrupoDetalle>()).ToList() };
    }

    public async Task DesconciliarAsync(decimal numConciliacion, int numGrupo, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_CONCILIACION_DESCONCILIAR", new { NUM_CONCILIACION = numConciliacion, NUM_GRUPO = numGrupo, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task CerrarAsync(decimal numConciliacion, ConciliacionCerrarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_CONCILIACION_CERRAR", new { NUM_CONCILIACION = numConciliacion, FEC_CORTE = dto.FEC_CORTE?.Date, FLG_PERMITIR_DIFERENCIA = dto.FLG_PERMITIR_DIFERENCIA, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task ReabrirAsync(decimal numConciliacion, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_CONCILIACION_REABRIR", new { NUM_CONCILIACION = numConciliacion, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }
}
