using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Rendicion de cuentas (script 360): una o varias operaciones de caja o bancos entregadas a una persona que rinde con facturas, boletas y recibos por honorarios; cada comprobante se aprueba 1 a 1.</summary>
public class RendicionCuentasGestionRepository : IRendicionCuentasGestionRepository
{
    private readonly IDbConnectionFactory _db;
    public RendicionCuentasGestionRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;
    private static string? N(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    public async Task<RendCtaCombos> CombosAsync()
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_RENDICION_CUENTAS_COMBOS", commandType: SP);
        var combos = new RendCtaCombos { Personas = (await g.ReadAsync<ComboboxItem>()).ToList(), CentrosCosto = (await g.ReadAsync<ComboboxItem>()).ToList(), Proyectos = (await g.ReadAsync<ComboboxItem>()).ToList(), Conceptos = (await g.ReadAsync<ComboboxItem>()).ToList() };
        var motivos = await conn.QueryAsync<(short COD_MOTIVO, string DES_MOTIVO, bool FLG_DEFAULT)>("PROC_FINANZAS_RENDICION_CUENTAS_MOTIVOS", commandType: SP);
        combos.Motivos = motivos.Select(m => new ComboboxItem { Id = m.COD_MOTIVO.ToString(), Texto = m.DES_MOTIVO, Grupo = m.FLG_DEFAULT ? "default" : null }).ToList();
        return combos;
    }

    /// <summary>Busca entre las entidades registradas por RUC (empieza con) o por nombre, como el cliente del POS.</summary>
    public async Task<List<KonSolutionsApi.Domain.Models.Comercial.PosCliente>> ProveedoresBuscarAsync(string buscar)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<KonSolutionsApi.Domain.Models.Comercial.PosCliente>("PROC_COMERCIAL_POS_CLIENTE_BUSCAR", new { BUSCAR = buscar ?? "" }, commandType: SP)).ToList();
    }

    /// <summary>Registra al proveedor nuevo como el cliente nuevo del POS (si el documento ya existe devuelve a esa persona) y lo deja marcado como PROVEEDOR (PRV).</summary>
    public async Task<KonSolutionsApi.Domain.Models.Comercial.PosCliente> ProveedorGuardarAsync(KonSolutionsApi.Domain.Models.Comercial.PosClienteGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var c = await conn.QueryFirstAsync<KonSolutionsApi.Domain.Models.Comercial.PosCliente>("PROC_COMERCIAL_POS_CLIENTE_GUARDAR", new { dto.COD_TIPO_DOCUMENTO_IDENTIDAD, dto.NUM_DOCUMENTO_IDENTIDAD, dto.DES_NOMBRE_COMPLETO, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_PROVEEDOR_MARCAR", new { c.COD_ENTIDAD, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
        return c;
    }

    public async Task FondoAgregarAsync(int numRendicion, decimal numOperacion, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_FONDO_AGREGAR", new { NUM_RENDICION = numRendicion, NUM_OPERACION = numOperacion, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task FondoQuitarAsync(int numRendicion, decimal numOperacion, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_FONDO_QUITAR", new { NUM_RENDICION = numRendicion, NUM_OPERACION = numOperacion, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    /// <summary>Aprueba o desaprueba un comprobante (1 a 1); con todos aprobados la cabecera queda aprobada.</summary>
    public async Task ComprobanteAprobarAsync(int numRendicion, int numSecuencia, bool aprobar, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(aprobar ? "PROC_FINANZAS_RENDICION_CUENTAS_COMPROBANTE_APROBAR" : "PROC_FINANZAS_RENDICION_CUENTAS_COMPROBANTE_DESAPROBAR", new { NUM_RENDICION = numRendicion, NUM_SECUENCIA = numSecuencia, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<List<RendCtaOperacion>> OperacionesDisponiblesAsync(decimal? persona, string? tipoSaldo)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<RendCtaOperacion>("PROC_FINANZAS_RENDICION_CUENTAS_OPERACIONES_DISPONIBLES", new { COD_ENTIDAD = persona, COD_TIPO_SALDO = N(tipoSaldo) }, commandType: SP)).ToList();
    }

    public async Task<int> CrearAsync(RendCtaCrearDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { FONDOS = System.Text.Json.JsonSerializer.Serialize(d.FONDOS), COD_CENTRO_COSTO = N(d.COD_CENTRO_COSTO), d.NUM_PROYECTO, FEC_LIMITE = d.FEC_LIMITE?.Date, d.COD_MOTIVO, DES_OBSERVACIONES = N(d.DES_OBSERVACIONES), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_RENDICION", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_CREAR", p, commandType: SP);
        return p.Get<int>("NUM_RENDICION");
    }

    public async Task<int> ComprobanteAgregarAsync(int numRendicion, RendCtaComprobanteDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { NUM_RENDICION = numRendicion, d.COD_CONCEPTO_FINANCIERO, d.COD_TIPO_COMPROBANTE, NUM_RUC = N(d.NUM_RUC), DES_PROVEEDOR = N(d.DES_PROVEEDOR), d.NUM_SERIE, d.NUM_CORRELATIVO, FEC_EMISION = d.FEC_EMISION.Date, d.VAL_IMPORTE, d.COD_AFECTACION_IGV, DES_CONCEPTO = N(d.DES_CONCEPTO), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_SECUENCIA", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_COMPROBANTE_AGREGAR", p, commandType: SP);
        return p.Get<int>("NUM_SECUENCIA");
    }

    public async Task<int> SinComprobanteAgregarAsync(int numRendicion, RendCtaSinCompDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { NUM_RENDICION = numRendicion, COD_CONCEPTO = N(d.COD_CONCEPTO), FEC_GASTO = d.FEC_GASTO.Date, d.VAL_IMPORTE, DES_DECLARACION = N(d.DES_DECLARACION), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_SECUENCIA", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_SINCOMP_AGREGAR", p, commandType: SP);
        return p.Get<int>("NUM_SECUENCIA");
    }

    public async Task<RendSinCompConfig> SinCompConfigAsync()
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_RENDICION_SINCOMP_CONFIG_SHOW", commandType: SP);
        var c = (await g.ReadAsync<RendSinCompConfig>()).FirstOrDefault() ?? new();
        c.Conceptos = (await g.ReadAsync<RendSinCompConcepto>()).ToList();
        return c;
    }

    public async Task SinCompConfigGuardarAsync(RendSinCompConfig d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_SINCOMP_CONFIG_GUARDAR", new { d.VAL_TOPE_GASTO, d.VAL_TOPE_PERSONA, d.COD_PERIODO, d.VAL_TOPE_RENDICION, CONCEPTOS = System.Text.Json.JsonSerializer.Serialize(d.Conceptos), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<int> ImagenAgregarAsync(int numRendicion, int numSecuencia, string nombre, string tipoContenido, byte[] archivo, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { NUM_RENDICION = numRendicion, NUM_SECUENCIA = numSecuencia, DES_NOMBRE = nombre, DES_TIPO_CONTENIDO = tipoContenido, IMG_ARCHIVO = archivo, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_IMAGEN", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_IMAGEN_AGREGAR", p, commandType: SP);
        return p.Get<int>("NUM_IMAGEN");
    }

    public async Task<(string Nombre, string Tipo, byte[] Archivo)?> ImagenAsync(int numImagen)
    {
        using var conn = _db.CreateConnection();
        var r = await conn.QueryFirstOrDefaultAsync<(int NUM_IMAGEN, string? DES_NOMBRE, string DES_TIPO_CONTENIDO, byte[] IMG_ARCHIVO)?>("PROC_FINANZAS_RENDICION_CUENTAS_IMAGEN_GET", new { NUM_IMAGEN = numImagen }, commandType: SP);
        return r is null ? null : (r.Value.DES_NOMBRE ?? "comprobante", r.Value.DES_TIPO_CONTENIDO, r.Value.IMG_ARCHIVO);
    }

    public async Task<List<RendCtaImagen>> ImagenesAsync(int numRendicion)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<RendCtaImagen>("PROC_FINANZAS_RENDICION_CUENTAS_IMAGENES_LISTAR", new { NUM_RENDICION = numRendicion }, commandType: SP)).ToList();
    }

    public async Task<List<RendCtaCompra>> ComprasDisponiblesAsync(DateTime? desde, DateTime? hasta, string? search)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<RendCtaCompra>("PROC_FINANZAS_RENDICION_CUENTAS_COMPRAS_DISPONIBLES", new { FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, SEARCH = N(search) }, commandType: SP)).ToList();
    }

    public async Task<int> CompraAsociarAsync(int numRendicion, RendCtaAsociarDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { NUM_RENDICION = numRendicion, d.NUM_REGISTRO, COD_CONCEPTO_FINANCIERO = N(d.COD_CONCEPTO_FINANCIERO), DES_CONCEPTO = N(d.DES_CONCEPTO), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_SECUENCIA", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_COMPRA_ASOCIAR", p, commandType: SP);
        return p.Get<int>("NUM_SECUENCIA");
    }

    public async Task ComprobanteQuitarAsync(int numRendicion, int numSecuencia, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_COMPROBANTE_QUITAR", new { NUM_RENDICION = numRendicion, NUM_SECUENCIA = numSecuencia, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task LiquidarAsync(int numRendicion, RendCtaLiquidarDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_LIQUIDAR", new { NUM_RENDICION = numRendicion, NUM_OPERACION_SALDO = d.NUM_OPERACION_SALDO, DES_OBSERVACION = N(d.DES_OBSERVACION), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task ModificarAsync(int numRendicion, RendCtaModificarDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_MODIFICAR", new { NUM_RENDICION = numRendicion, COD_CENTRO_COSTO = N(d.COD_CENTRO_COSTO), d.NUM_PROYECTO, FEC_LIMITE = d.FEC_LIMITE?.Date, d.COD_MOTIVO, DES_OBSERVACIONES = N(d.DES_OBSERVACIONES), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task AnularAsync(int numRendicion, string motivo, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_RENDICION_CUENTAS_ANULAR", new { NUM_RENDICION = numRendicion, DES_MOTIVO = motivo, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<RendCtaListado> ListarAsync(DateTime? desde, DateTime? hasta, string? estado, decimal? entidad)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_RENDICION_CUENTAS_LISTAR", new { FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, COD_ESTADO_ALIAS = N(estado), COD_ENTIDAD = entidad }, commandType: SP);
        return new RendCtaListado { Rendiciones = (await g.ReadAsync<RendCta>()).ToList(), Comprobantes = (await g.ReadAsync<RendCtaDetalle>()).ToList(), Fondos = (await g.ReadAsync<RendCtaFondo>()).ToList() };
    }
}
