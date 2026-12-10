using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Finanzas;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Registro de Movimientos de Caja (CAJAS) y de Transacciones Bancarias (BANCO) sobre FINANZAS.OPERACIONES_CAJA_BANCOS. Las reglas viven en los SP del script 216;
/// los errores de negocio (THROW) vuelven como excepcion con el mensaje.</summary>
public class CajaBancosRepository : ICajaBancosRepository
{
    private readonly IDbConnectionFactory _db;
    public CajaBancosRepository(IDbConnectionFactory db) => _db = db;

    private static string? Nulo(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    public async Task<CajaBancoCombos> LoadcombosAsync(string clase)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_CAJA_BANCOS_LOADCOMBOS", new { COD_CLASE_OPERACION = clase }, commandType: CommandType.StoredProcedure);
        return new CajaBancoCombos
        {
            TIPOS_OPERACION = (await g.ReadAsync<CajaBancoTipoOperacion>()).ToList(),
            MONEDAS = (await g.ReadAsync<CajaBancoMoneda>()).ToList(),
            FORMAS_PAGO = (await g.ReadAsync<CajaBancoFormaPago>()).ToList(),
            CAJAS = (await g.ReadAsync<CajaBancoCaja>()).ToList(),
            CUENTAS = (await g.ReadAsync<CajaBancoCuenta>()).ToList(),
            ESTADOS = (await g.ReadAsync<CajaBancoEstado>()).ToList(),
            TURNOS = (await g.ReadAsync<CajaBancoTurno>()).ToList()
        };
    }

    public async Task<IEnumerable<CajaBancoOperacion>> SearchAsync(string clase, CajaBancoSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CajaBancoOperacion>("PROC_FINANZAS_CAJA_BANCOS_SEARCH",
            new { COD_CLASE_OPERACION = clase, FEC_DESDE = dto.FEC_DESDE?.Date, FEC_HASTA = dto.FEC_HASTA?.Date, COD_ESTADO_ALIAS = Nulo(dto.COD_ESTADO_ALIAS), BUSCA = Nulo(dto.SEARCH) },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<CajaBancoDocumento?> GetByIdAsync(decimal numOperacion)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_CAJA_BANCOS_SHOWBYID", new { NUM_OPERACION = numOperacion }, commandType: CommandType.StoredProcedure);
        var cab = (await g.ReadAsync<CajaBancoCabecera>()).FirstOrDefault();
        if (cab is null) return null;
        var detalle = (await g.ReadAsync<CajaBancoDetalle>()).ToList();
        var origen = g.IsConsumed ? new List<CajaBancoOrigen>() : (await g.ReadAsync<CajaBancoOrigen>()).ToList();
        return new CajaBancoDocumento { Cabecera = cab, Detalle = detalle, Origen = origen };
    }

    public async Task<CajaBancoGuardarResultado> GuardarAsync(string clase, CajaBancoGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var detalle = dto.DETALLE is { Count: > 0 }
            ? JsonSerializer.Serialize(dto.DETALLE.Select(d => new { NUM_REGISTRO_COMPROBANTES = d.NUM_REGISTRO_COMPROBANTES, NUM_LETRA = d.NUM_LETRA, COD_FORMA_PAGO = d.COD_FORMA_PAGO, VAL_OPERACION = d.VAL_OPERACION }))
            : null;
        var p = new DynamicParameters();
        p.Add("NUM_OPERACION", dto.NUM_OPERACION ?? 0);
        p.Add("COD_CLASE_OPERACION", clase);
        p.Add("COD_TIPO_OPERACION", dto.COD_TIPO_OPERACION);
        p.Add("FEC_OPERACION", dto.FEC_OPERACION?.Date, DbType.Date);
        p.Add("COD_BANCO", Nulo(dto.COD_BANCO));
        p.Add("NUM_CUENTA_BANCARIA", Nulo(dto.NUM_CUENTA_BANCARIA));
        p.Add("NUM_OPERACION_BANCARIA", dto.NUM_OPERACION_BANCARIA);
        p.Add("COD_CAJA", Nulo(dto.COD_CAJA));
        p.Add("COD_MONEDA", Nulo(dto.COD_MONEDA));
        p.Add("FAC_TIPO_CAMBIO", dto.FAC_TIPO_CAMBIO);
        p.Add("COD_ENTIDAD", dto.COD_ENTIDAD);
        p.Add("VAL_OPERACION", dto.VAL_OPERACION);
        p.Add("COD_BANCO_DESTINO", Nulo(dto.COD_BANCO_DESTINO));
        p.Add("NUM_CUENTA_BANCARIA_DESTINO", Nulo(dto.NUM_CUENTA_BANCARIA_DESTINO));
        p.Add("COD_CAJA_DESTINO", Nulo(dto.COD_CAJA_DESTINO));
        p.Add("DES_OBSERVACION", Nulo(dto.DES_OBSERVACION));
        p.Add("NUM_PROYECTO", Nulo(dto.NUM_PROYECTO));
        p.Add("DETALLE", detalle, DbType.String);
        p.Add("COD_USUARIO", codUsuario);
        p.Add("COD_ESTACION", codEstacion);
        p.Add("MOSTRAR", false);
        p.Add("NUM_OPERACION_GENERADO", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 15, scale: 0);
        await conn.ExecuteAsync("PROC_FINANZAS_CAJA_BANCOS_GUARDAR", p, commandType: CommandType.StoredProcedure);
        var num = p.Get<decimal>("NUM_OPERACION_GENERADO");
        var rel = await conn.ExecuteScalarAsync<decimal?>("SELECT NUM_OPERACION_RELACIONADA FROM FINANZAS.OPERACIONES_CAJA_BANCOS WHERE NUM_OPERACION = @n", new { n = num });
        return new CajaBancoGuardarResultado { NUM_OPERACION = num, NUM_OPERACION_RELACIONADA = rel };
    }

    public async Task AnularAsync(decimal numOperacion, string justificacion, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_CAJA_BANCOS_ANULAR", new { NUM_OPERACION = numOperacion, DES_JUSTIFICACION = justificacion, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CajaBancoPorPagar>> PorPagarAsync(decimal codEntidad, string? codMoneda, decimal numOperacion, bool cobro = false)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CajaBancoPorPagar>("PROC_FINANZAS_CAJA_BANCOS_POR_PAGAR", new { COD_ENTIDAD = codEntidad, COD_MONEDA = Nulo(codMoneda), NUM_OPERACION = numOperacion, FLG_COBRO = cobro }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CajaBancoBusqueda>> BuscarEntidadesAsync(string texto, bool soloPersonas = false)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CajaBancoBusqueda>(
            "SELECT TOP 30 CONVERT(NVARCHAR(30), COD_ENTIDAD) AS Id, ISNULL(NULLIF(DES_NOMBRE_COMPLETO, N''), DES_COMERCIAL) + ISNULL(N' - ' + NUM_DOCUMENTO_IDENTIDAD, N'') AS Texto, NUM_DOCUMENTO_IDENTIDAD AS Extra " +
            "FROM ESTANDAR.ENTIDADES WHERE (DES_NOMBRE_COMPLETO LIKE @t OR DES_COMERCIAL LIKE @t OR NUM_DOCUMENTO_IDENTIDAD LIKE @t) " +
            (soloPersonas ? "AND EXISTS (SELECT 1 FROM ESTANDAR.ENTIDADES_TIPOS_ENTIDADES T WHERE T.COD_ENTIDAD = ENTIDADES.COD_ENTIDAD AND T.COD_TIPO_ENTIDAD = N'PER') " : "") + "ORDER BY DES_NOMBRE_COMPLETO", new { t = "%" + texto.Trim() + "%" });
    }

    public async Task<IEnumerable<CajaBancoCajaSaldo>> CajaSaldosAsync(string codCaja)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CajaBancoCajaSaldo>("PROC_FINANZAS_CAJA_BANCOS_CAJAS_SALDOS", new { COD_CAJA = codCaja, NUM_FILAS = 50 }, commandType: CommandType.StoredProcedure);
    }

    public async Task<CajaBancoCajaSaldo?> CajaAperturaAsync(string codCaja, CajaBancoAperturaDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<CajaBancoCajaSaldo>("PROC_FINANZAS_CAJA_APERTURA",
            new { COD_CAJA = codCaja, FEC_CIERRE = dto.FEC_CIERRE?.Date, COD_TURNO = Nulo(dto.COD_TURNO), COD_ENTIDAD_CAJERO = dto.COD_ENTIDAD_CAJERO, VAL_SALDO_INICIAL = dto.VAL_SALDO_INICIAL, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion },
            commandType: CommandType.StoredProcedure)).FirstOrDefault();
    }

    public async Task<CajaBancoCajaSaldo?> CajaCierreAsync(string codCaja, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<CajaBancoCajaSaldo>("PROC_FINANZAS_CAJA_CIERRE", new { COD_CAJA = codCaja, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure)).FirstOrDefault();
    }

    public async Task<CajaBancoCajaSaldo?> CajaLiquidacionAsync(string codCaja, CajaBancoLiquidacionDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<CajaBancoCajaSaldo>("PROC_FINANZAS_CAJA_LIQUIDACION",
            new { COD_CAJA = codCaja, FEC_CIERRE = dto.FEC_CIERRE?.Date, COD_TURNO = Nulo(dto.COD_TURNO), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure)).FirstOrDefault();
    }
}
