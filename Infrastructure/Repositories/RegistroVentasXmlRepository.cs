using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Datos del comprobante de venta para el XML y almacen del XML firmado (FINANZAS.COMPROBANTES_PAGO_XML).</summary>
public class RegistroVentasXmlRepository : IRegistroVentasXmlRepository
{
    private readonly IDbConnectionFactory _db;
    public RegistroVentasXmlRepository(IDbConnectionFactory db) => _db = db;

    private class Cabecera
    {
        public decimal NUM_REGISTRO { get; set; }
        public string? NUM_COMPROBANTE_PAGO { get; set; }
        public DateTime? FEC_COMPROBANTE_PAGO { get; set; }
        public DateTime? FEC_VENCIMIENTO { get; set; }
        public string? COD_MONEDA { get; set; }
        public decimal? VAL_TOTAL { get; set; }
        public string? DES_OBSERVACION { get; set; }
        public string? COD_TIPO_OPERACION_SUNAT { get; set; }
        public int? COD_COMPROBANTE_PAGO_SUNAT { get; set; }
        public string? COD_ESTADO_ALIAS { get; set; }
        public string? EMISOR_RUC { get; set; }
        public string? EMISOR_RAZON_SOCIAL { get; set; }
        public string? EMISOR_NOMBRE_COMERCIAL { get; set; }
        public string? EMISOR_DOMICILIO { get; set; }
        public string? EMISOR_UBIGEO { get; set; }
        public string? EMISOR_COD_ESTABLECIMIENTO { get; set; }
        public string? CLIENTE_DOC_TIPO { get; set; }
        public string? CLIENTE_DOC_NUMERO { get; set; }
        public string? CLIENTE_NOMBRE { get; set; }
        public string? COD_TIPO_NOTA { get; set; }
        public string? DES_SUSTENTO_NOTA { get; set; }
        public string? ORIGEN_NUM_COMPROBANTE { get; set; }
        public int? ORIGEN_COD_SUNAT { get; set; }
    }

    private class Linea
    {
        public int NUM_SECUENCIA { get; set; }
        public string? COD_PRODUCTO { get; set; }
        public string? DES_PRODUCTO { get; set; }
        public string? COD_UNIDAD_MEDIDA_SUNAT { get; set; }
        public decimal CAN_PRODUCTO { get; set; }
        public decimal PRE_UNITARIO { get; set; }
        public decimal VAL_DESCUENTO { get; set; }
        public decimal VAL_VENTA { get; set; }
        public decimal? TAS_IGV { get; set; }
        public string? COD_TIPO_AFECTACION_IGV { get; set; }
    }

    public async Task<DatosComprobanteUbl?> DatosXmlAsync(decimal numRegistro)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_REGISTRO_VENTAS_XML_DATOS", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure);
        var c = (await g.ReadAsync<Cabecera>()).FirstOrDefault();
        if (c is null) return null;
        var lineas = (await g.ReadAsync<Linea>()).ToList();
        return new DatosComprobanteUbl
        {
            NUM_REGISTRO = c.NUM_REGISTRO, NUM_COMPROBANTE_PAGO = c.NUM_COMPROBANTE_PAGO ?? "", FEC_COMPROBANTE_PAGO = c.FEC_COMPROBANTE_PAGO ?? DateTime.Today, FEC_VENCIMIENTO = c.FEC_VENCIMIENTO,
            COD_MONEDA = c.COD_MONEDA ?? "PEN", VAL_TOTAL = c.VAL_TOTAL ?? 0, DES_OBSERVACION = c.DES_OBSERVACION, COD_TIPO_OPERACION_SUNAT = c.COD_TIPO_OPERACION_SUNAT ?? "0101",
            COD_COMPROBANTE_PAGO_SUNAT = c.COD_COMPROBANTE_PAGO_SUNAT ?? 0, COD_ESTADO_ALIAS = c.COD_ESTADO_ALIAS ?? "", EMISOR_RUC = (c.EMISOR_RUC ?? "").Trim(), EMISOR_RAZON_SOCIAL = (c.EMISOR_RAZON_SOCIAL ?? "").Trim(),
            EMISOR_NOMBRE_COMERCIAL = c.EMISOR_NOMBRE_COMERCIAL, EMISOR_DOMICILIO = c.EMISOR_DOMICILIO, EMISOR_UBIGEO = c.EMISOR_UBIGEO?.Trim(), EMISOR_COD_ESTABLECIMIENTO = c.EMISOR_COD_ESTABLECIMIENTO ?? "0000",
            CLIENTE_DOC_TIPO = c.CLIENTE_DOC_TIPO, CLIENTE_DOC_NUMERO = c.CLIENTE_DOC_NUMERO, CLIENTE_NOMBRE = c.CLIENTE_NOMBRE, COD_TIPO_NOTA = c.COD_TIPO_NOTA, DES_SUSTENTO_NOTA = c.DES_SUSTENTO_NOTA,
            ORIGEN_NUM_COMPROBANTE = c.ORIGEN_NUM_COMPROBANTE, ORIGEN_COD_SUNAT = c.ORIGEN_COD_SUNAT,
            Lineas = lineas.Select(l => new LineaComprobanteUbl
            {
                NUM_SECUENCIA = l.NUM_SECUENCIA, COD_PRODUCTO = l.COD_PRODUCTO, DES_PRODUCTO = l.DES_PRODUCTO, COD_UNIDAD_MEDIDA_SUNAT = string.IsNullOrWhiteSpace(l.COD_UNIDAD_MEDIDA_SUNAT) ? "NIU" : l.COD_UNIDAD_MEDIDA_SUNAT!.Trim(),
                CAN_PRODUCTO = l.CAN_PRODUCTO, PRE_UNITARIO = l.PRE_UNITARIO, VAL_DESCUENTO = l.VAL_DESCUENTO, VAL_VENTA = l.VAL_VENTA, TAS_IGV = l.TAS_IGV ?? 0, COD_TIPO_AFECTACION_IGV = l.COD_TIPO_AFECTACION_IGV ?? "10"
            }).ToList()
        };
    }

    public async Task CompletarParaPdfAsync(DatosComprobanteUbl datos)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_REGISTRO_VENTAS_PDF_DATOS", new { NUM_REGISTRO = datos.NUM_REGISTRO }, commandType: CommandType.StoredProcedure);
        datos.Calculos = (await g.ReadAsync<CalculoComprobante>()).ToList();
        var extra = (await g.ReadAsync<(byte[]? IMG_LOGO, bool FLG_POR_CONSUMO)>()).FirstOrDefault();
        datos.EMISOR_LOGO = extra.IMG_LOGO; datos.FLG_POR_CONSUMO = extra.FLG_POR_CONSUMO;
        datos.Pagos = g.IsConsumed ? new() : (await g.ReadAsync<PagoComprobante>()).ToList();
    }

    public async Task GuardarXmlAsync(decimal numRegistro, string nombre, string hash, string xml, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_XML_GUARDAR", new { NUM_REGISTRO = numRegistro, DES_NOMBRE_ARCHIVO = nombre, COD_HASH = hash, DES_XML = xml, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(string Nombre, string Hash, string Xml)?> LeerXmlAsync(decimal numRegistro)
    {
        using var conn = _db.CreateConnection();
        var f = await conn.QueryFirstOrDefaultAsync<(string DES_NOMBRE_ARCHIVO, string COD_HASH, string DES_XML)?>("PROC_FINANZAS_REGISTRO_VENTAS_XML_LEER", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure);
        return f is null ? null : (f.Value.DES_NOMBRE_ARCHIVO, f.Value.COD_HASH, f.Value.DES_XML);
    }
}
