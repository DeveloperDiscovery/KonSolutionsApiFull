using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Finanzas;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Letras de cambio por cobrar y por pagar sobre los SP del script 222. Los errores de negocio (THROW) vuelven como excepcion con su mensaje.</summary>
public class LetrasCambioRepository : ILetrasCambioRepository
{
    private readonly IDbConnectionFactory _db;
    public LetrasCambioRepository(IDbConnectionFactory db) => _db = db;
    private static string? Nulo(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    private const CommandType SP = CommandType.StoredProcedure;

    public async Task<LetraCombos> LoadcombosAsync(string clase)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_LETRA_LOADCOMBOS", new { COD_CLASE_OPERACION = clase }, commandType: SP);
        return new LetraCombos
        {
            TIPOS = (await g.ReadAsync<LetraTipo>()).ToList(), TIPOS_LETRA = (await g.ReadAsync<LetraTipoLetra>()).ToList(), MONEDAS = (await g.ReadAsync<LetraMoneda>()).ToList(),
            CUENTAS = (await g.ReadAsync<LetraCuenta>()).ToList(), TIPOS_BANCO = (await g.ReadAsync<LetraTipoBanco>()).ToList(), TRANSICIONES = (await g.ReadAsync<LetraTransicion>()).ToList(), ESTADOS = (await g.ReadAsync<LetraEstadoItem>()).ToList()
        };
    }

    public async Task<IEnumerable<LetraLista>> SearchAsync(string clase, LetraSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<LetraLista>("PROC_FINANZAS_LETRA_SEARCH",
            new { COD_CLASE_OPERACION = clase, FEC_DESDE = dto.FEC_DESDE?.Date, FEC_HASTA = dto.FEC_HASTA?.Date, COD_ESTADO_ALIAS = Nulo(dto.COD_ESTADO_ALIAS), COD_TIPO_OPERACION = Nulo(dto.COD_TIPO_OPERACION), BUSCA = Nulo(dto.SEARCH) }, commandType: SP);
    }

    public async Task<LetraFicha?> GetByIdAsync(decimal numLetra)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_LETRA_SHOWBYID", new { NUM_LETRA = numLetra }, commandType: SP);
        var cab = (await g.ReadAsync<LetraCabecera>()).FirstOrDefault();
        if (cab is null) return null;
        return new LetraFicha { Cabecera = cab, Documentos = (await g.ReadAsync<LetraComprobante>()).ToList(), Movimientos = (await g.ReadAsync<LetraMovimiento>()).ToList() };
    }

    public async Task<decimal> GuardarAsync(string clase, LetraGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var docs = dto.DOCUMENTOS is { Count: > 0 } ? JsonSerializer.Serialize(dto.DOCUMENTOS.Select(d => new { d.NUM_REGISTRO, d.VAL_CANJEADO })) : null;
        var p = new DynamicParameters();
        p.Add("NUM_LETRA", dto.NUM_LETRA ?? 0); p.Add("COD_CLASE_OPERACION", clase); p.Add("COD_TIPO_OPERACION", dto.COD_TIPO_OPERACION); p.Add("COD_TIPO_LETRA", Nulo(dto.COD_TIPO_LETRA) ?? "PLZ"); p.Add("NUM_LETRA_CAMBIO", Nulo(dto.NUM_LETRA_CAMBIO) ?? "");
        p.Add("COD_ENTIDAD", dto.COD_ENTIDAD); p.Add("COD_ENTIDAD_AVAL", dto.COD_ENTIDAD_AVAL); p.Add("FEC_EMISION", dto.FEC_EMISION?.Date, DbType.Date); p.Add("FEC_VENCIMIENTO", dto.FEC_VENCIMIENTO?.Date, DbType.Date);
        p.Add("COD_MONEDA", Nulo(dto.COD_MONEDA)); p.Add("VAL_NOMINAL", dto.VAL_NOMINAL); p.Add("PRC_INTERES", dto.PRC_INTERES); p.Add("DES_LUGAR_PAGO", Nulo(dto.DES_LUGAR_PAGO)); p.Add("DES_OBSERVACION", Nulo(dto.DES_OBSERVACION));
        p.Add("DOCUMENTOS", docs, DbType.String); p.Add("COD_USUARIO", codUsuario); p.Add("COD_ESTACION", codEstacion); p.Add("MOSTRAR", false);
        p.Add("NUM_LETRA_GENERADO", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 15, scale: 0);
        await conn.ExecuteAsync("PROC_FINANZAS_LETRA_GUARDAR", p, commandType: SP);
        return p.Get<decimal>("NUM_LETRA_GENERADO");
    }

    public async Task<LetraMovimientoResultado> MovimientoAsync(decimal numLetra, LetraMovimientoDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QuerySingleAsync<LetraMovimientoResultado>("PROC_FINANZAS_LETRA_MOVIMIENTO", new
        {
            NUM_LETRA = numLetra, COD_ACCION = dto.COD_ACCION, FEC_MOVIMIENTO = dto.FEC_MOVIMIENTO?.Date, dto.VAL_IMPORTE, dto.VAL_INTERESES, dto.VAL_COMISION, dto.VAL_ITF,
            COD_BANCO = Nulo(dto.COD_BANCO), NUM_CUENTA_BANCARIA = Nulo(dto.NUM_CUENTA_BANCARIA), dto.NUM_OPERACION_BANCARIA, COD_TIPO_OPERACION_BANCO = Nulo(dto.COD_TIPO_OPERACION_BANCO), dto.COD_ENTIDAD_ENDOSATARIO, NUM_LETRA_CAMBIO_NUEVA = Nulo(dto.NUM_LETRA_CAMBIO_NUEVA),
            FEC_VENCIMIENTO_NUEVO = dto.FEC_VENCIMIENTO_NUEVO?.Date, dto.PRC_INTERES_NUEVO, DES_OBSERVACION = Nulo(dto.DES_OBSERVACION), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion
        }, commandType: SP);
    }

    public async Task<IEnumerable<LetraComprobante>> DocumentosDisponiblesAsync(string clase, decimal codEntidad, string codMoneda, decimal numLetra)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<LetraComprobante>("PROC_FINANZAS_LETRA_DOCUMENTOS_DISPONIBLES", new { COD_CLASE_OPERACION = clase, COD_ENTIDAD = codEntidad, COD_MONEDA = codMoneda, NUM_LETRA = numLetra }, commandType: SP);
    }

    public async Task AnexarAsync(decimal numLetra, List<LetraCanjeDto> documentos, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_LETRA_DOCUMENTOS_ANEXAR", new { NUM_LETRA = numLetra, DOCUMENTOS = JsonSerializer.Serialize(documentos.Select(d => new { d.NUM_REGISTRO, d.VAL_CANJEADO })), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task QuitarAsync(decimal numLetra, decimal numRegistro, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_LETRA_DOCUMENTOS_QUITAR", new { NUM_LETRA = numLetra, NUM_REGISTRO = numRegistro, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<IEnumerable<CajaBancoBusqueda>> BuscarEntidadesAsync(string texto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CajaBancoBusqueda>(
            "SELECT TOP 30 CONVERT(NVARCHAR(30), COD_ENTIDAD) AS Id, ISNULL(NULLIF(DES_NOMBRE_COMPLETO, N''), DES_COMERCIAL) + ISNULL(N' - ' + NUM_DOCUMENTO_IDENTIDAD, N'') AS Texto, NUM_DOCUMENTO_IDENTIDAD AS Extra " +
            "FROM ESTANDAR.ENTIDADES WHERE DES_NOMBRE_COMPLETO LIKE @t OR DES_COMERCIAL LIKE @t OR NUM_DOCUMENTO_IDENTIDAD LIKE @t ORDER BY DES_NOMBRE_COMPLETO", new { t = "%" + texto.Trim() + "%" });
    }
}
