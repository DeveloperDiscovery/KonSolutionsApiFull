using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class RegistroVentasSunatRepository : IRegistroVentasSunatRepository
{
    private readonly IDbConnectionFactory _db;
    public RegistroVentasSunatRepository(IDbConnectionFactory db) => _db = db;
    private const string P = "PROC_FINANZAS_REGISTRO_VENTAS_";

    public async Task ResultadoAsync(decimal numRegistro, string resultado, string? codigo, string? descripcion, byte[]? cdr, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_REGISTRO", numRegistro); p.Add("COD_RESULTADO", resultado); p.Add("COD_RESPUESTA", Cortar(codigo, 20)); p.Add("DES_RESPUESTA", Cortar(descripcion, 1000));
        p.Add("IMG_CDR", cdr, DbType.Binary, size: -1); p.Add("COD_USUARIO", codUsuario); p.Add("COD_ESTACION", codEstacion);
        await conn.ExecuteAsync(P + "SUNAT_RESULTADO", p, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<SunatEnvioHistorial>> EnviosAsync(decimal numRegistro)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<SunatEnvioHistorial>(P + "SUNAT_ENVIOS", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure);
    }

    public async Task<byte[]?> CdrAsync(decimal numRegistro)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<byte[]?>(P + "SUNAT_CDR", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ResumenCrearAsync(string tipo, DateTime fecha, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<int>(P + "RESUMEN_CREAR", new { COD_TIPO = tipo, FEC_REFERENCIA = fecha.Date, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ResumenSunat>> ResumenSearchAsync(string? tipo, string? estado)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ResumenSunat>(P + "RESUMEN_SEARCH", new { COD_TIPO = string.IsNullOrWhiteSpace(tipo) ? null : tipo, COD_ESTADO = string.IsNullOrWhiteSpace(estado) ? null : estado }, commandType: CommandType.StoredProcedure);
    }

    private class Cab { public int NUM_RESUMEN { get; set; } public string COD_TIPO { get; set; } = ""; public DateTime FEC_REFERENCIA { get; set; } public DateTime FEC_GENERACION { get; set; } public string DES_IDENTIFICADOR { get; set; } = ""; public string? EMISOR_RUC { get; set; } public string? EMISOR_RAZON_SOCIAL { get; set; } }
    private class Lin { public int NUM_LINEA { get; set; } public decimal NUM_REGISTRO { get; set; } public string COD_CONDICION { get; set; } = "1"; public string? DES_MOTIVO { get; set; } public string? NUM_COMPROBANTE_PAGO { get; set; } public int? COD_COMPROBANTE_PAGO_SUNAT { get; set; } }

    /// <summary>Cabecera y comprobantes del lote; el detalle de importes de cada comprobante lo completa quien llama.</summary>
    public async Task<DatosResumenUbl?> ResumenDatosAsync(int numResumen)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync(P + "RESUMEN_DATOS", new { NUM_RESUMEN = numResumen }, commandType: CommandType.StoredProcedure);
        var c = (await g.ReadAsync<Cab>()).FirstOrDefault();
        if (c is null) return null;
        var lineas = (await g.ReadAsync<Lin>()).ToList();
        return new DatosResumenUbl
        {
            NUM_RESUMEN = c.NUM_RESUMEN, COD_TIPO = c.COD_TIPO.Trim(), FEC_REFERENCIA = c.FEC_REFERENCIA, FEC_GENERACION = c.FEC_GENERACION, DES_IDENTIFICADOR = c.DES_IDENTIFICADOR, EMISOR_RUC = (c.EMISOR_RUC ?? "").Trim(), EMISOR_RAZON_SOCIAL = (c.EMISOR_RAZON_SOCIAL ?? "").Trim(),
            Lineas = lineas.Select(l => new LineaResumenUbl { NUM_LINEA = l.NUM_LINEA, COD_CONDICION = l.COD_CONDICION.Trim(), DES_MOTIVO = l.DES_MOTIVO, NUM_COMPROBANTE_PAGO = l.NUM_COMPROBANTE_PAGO ?? "", COD_COMPROBANTE_PAGO_SUNAT = l.COD_COMPROBANTE_PAGO_SUNAT ?? 0, NUM_REGISTRO = l.NUM_REGISTRO }).ToList()
        };
    }

    public async Task ResumenGuardarXmlAsync(int numResumen, string xml, string hash)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(P + "RESUMEN_GUARDAR_XML", new { NUM_RESUMEN = numResumen, DES_XML = xml, COD_HASH = hash }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(string Id, string? Xml, string? Hash, byte[]? Cdr, string Estado, string? Ticket)?> ResumenLeerAsync(int numResumen)
    {
        using var conn = _db.CreateConnection();
        var f = await conn.QueryFirstOrDefaultAsync<dynamic>(P + "RESUMEN_LEER", new { NUM_RESUMEN = numResumen }, commandType: CommandType.StoredProcedure);
        if (f is null) return null;
        return ((string)f.DES_IDENTIFICADOR, (string?)f.DES_XML, (string?)f.COD_HASH, (byte[]?)f.IMG_CDR, ((string)f.COD_ESTADO).Trim(), (string?)f.NUM_TICKET);
    }

    public async Task ResumenResultadoAsync(int numResumen, string resultado, string? ticket, string? codigo, string? descripcion, byte[]? cdr, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_RESUMEN", numResumen); p.Add("COD_RESULTADO", resultado); p.Add("NUM_TICKET", ticket); p.Add("COD_RESPUESTA", Cortar(codigo, 20)); p.Add("DES_RESPUESTA", Cortar(descripcion, 1000));
        p.Add("IMG_CDR", cdr, DbType.Binary, size: -1); p.Add("COD_USUARIO", codUsuario); p.Add("COD_ESTACION", codEstacion);
        await conn.ExecuteAsync(P + "RESUMEN_RESULTADO", p, commandType: CommandType.StoredProcedure);
    }

    private static string? Cortar(string? s, int n) => s is null ? null : s.Length <= n ? s : s[..n];
}
