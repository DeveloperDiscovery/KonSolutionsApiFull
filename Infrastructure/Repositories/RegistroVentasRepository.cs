using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Registro de Ventas (comprobantes emitidos, clase VNTAS) sobre FINANZAS.COMPROBANTES_PAGO. Los errores de negocio (THROW) vuelven como excepcion con el mensaje.</summary>
public class RegistroVentasRepository : IRegistroVentasRepository
{
    private const string Clase = "VNTAS";
    private readonly IDbConnectionFactory _db;
    public RegistroVentasRepository(IDbConnectionFactory db) => _db = db;

    public async Task<RegistroVentaCombos> LoadcombosAsync()
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_REGISTRO_VENTAS_LOADCOMBOS", new { COD_CLASE_OPERACION = Clase }, commandType: CommandType.StoredProcedure);
        var r = new RegistroVentaCombos
        {
            TIPOS_OPERACION = (await g.ReadAsync<RegistroCompraTipoOperacion>()).ToList(),
            TIPOS_COMPROBANTE_POR_OPERACION = (await g.ReadAsync<RegistroCompraTipoComprobante>()).ToList(),
            TIPOS_COMPROBANTE = (await g.ReadAsync<RegistroCompraTipoComprobante>()).ToList(),
            MONEDAS = Combo(await g.ReadAsync(), "COD_MONEDA", "DES_MONEDA"),
            FORMAS_PAGO = Combo(await g.ReadAsync(), "COD_FORMA_PAGO", "DES_FORMA_PAGO"),
            CONDICIONES_PAGO = Combo(await g.ReadAsync(), "COD_CONDICION_PAGO", "DES_CONDICION_PAGO"),
            SERIES = (await g.ReadAsync<RegistroVentaSerie>()).ToList(),
            ESTADOS = (await g.ReadAsync<RegistroVentaEstado>()).ToList(),
            INCOTERMS = Combo(await g.ReadAsync(), "COD_INCOTERM", "DES_INCOTERM"),
            PROYECTOS = Combo(await g.ReadAsync(), "NUM_PROYECTO", "DES_PROYECTO"),
            TIPOS_DESCUENTO = (await g.ReadAsync<RegistroCompraTipoDescuento>()).ToList()
        };
        return r;
    }

    private static List<RegistroCompraCombo> Combo(IEnumerable<dynamic> filas, string colId, string colTexto)
    {
        var lista = new List<RegistroCompraCombo>();
        foreach (IDictionary<string, object?> f in filas)
        {
            f.TryGetValue(colId, out var id); f.TryGetValue(colTexto, out var texto);
            lista.Add(new RegistroCompraCombo { Id = id?.ToString()?.Trim(), Texto = texto?.ToString()?.Trim() });
        }
        return lista;
    }

    public async Task<IEnumerable<RegistroVenta>> SearchAsync(RegistroVentaSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<RegistroVenta>("PROC_FINANZAS_REGISTRO_VENTAS_SEARCH",
            new { COD_CLASE_OPERACION = Clase, dto.SEARCH, dto.COD_TIPO_OPERACION, dto.COD_ENTIDAD, dto.COD_ESTADO_ALIAS, dto.FEC_DESDE, dto.FEC_HASTA, NUM_FILAS = dto.NUM_FILAS ?? 1000 },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<RegistroVentaDocumento?> GetByIdAsync(decimal numRegistro)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_FINANZAS_REGISTRO_VENTAS_SHOWBYID", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure);
        var cab = (await g.ReadAsync<RegistroVenta>()).FirstOrDefault();
        if (cab is null) return null;
        var conceptos = (await g.ReadAsync<RegistroVentaConcepto>()).ToList();
        var lineas = (await conn.QueryAsync<RegistroVentaLinea>("PROC_FINANZAS_REGISTRO_VENTAS_DETALLE_SEARCH", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure)).ToList();
        return new RegistroVentaDocumento { Cabecera = cab, Conceptos = conceptos, Lineas = lineas };
    }

    public async Task<decimal> GuardarAsync(RegistroVentaGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_REGISTRO", dto.NUM_REGISTRO ?? 0);
        p.Add("COD_TIPO_OPERACION", dto.COD_TIPO_OPERACION);
        p.Add("COD_ENTIDAD", dto.COD_ENTIDAD);
        p.Add("NUM_SECUENCIA_DIRECCION", dto.NUM_SECUENCIA_DIRECCION is null ? (int?)null : (int)dto.NUM_SECUENCIA_DIRECCION);
        p.Add("COD_TIPO_COMPROBANTE_PAGO", dto.COD_TIPO_COMPROBANTE_PAGO);
        p.Add("FEC_COMPROBANTE_PAGO", dto.FEC_COMPROBANTE_PAGO?.Date, DbType.Date);
        p.Add("FEC_VENCIMIENTO", dto.FEC_VENCIMIENTO?.Date, DbType.Date);
        p.Add("COD_SUCURSAL", Nulo(dto.COD_SUCURSAL));
        p.Add("COD_MONEDA", Nulo(dto.COD_MONEDA));
        p.Add("FAC_TIPO_CAMBIO", dto.FAC_TIPO_CAMBIO);
        p.Add("COD_FORMA_PAGO", Nulo(dto.COD_FORMA_PAGO));
        p.Add("COD_CONDICION_PAGO", Nulo(dto.COD_CONDICION_PAGO));
        p.Add("TAS_DESCUENTO", dto.TAS_DESCUENTO);
        p.Add("DES_OBSERVACION", Nulo(dto.DES_OBSERVACION));
        p.Add("NUM_PEDIDO_COMERCIAL", dto.NUM_PEDIDO_COMERCIAL);
        p.Add("FEC_RECEPCION", dto.FEC_RECEPCION?.Date, DbType.Date);
        p.Add("COD_CENTRO_COSTO_SOLICITANTE", Nulo(dto.COD_CENTRO_COSTO_SOLICITANTE));
        p.Add("COD_CENTRO_COSTO_DESTINO", Nulo(dto.COD_CENTRO_COSTO_DESTINO));
        p.Add("COD_MOTIVO", dto.COD_MOTIVO);
        p.Add("NUM_PROYECTO", dto.NUM_PROYECTO);
        p.Add("NUM_LOTE_CONTROL", Nulo(dto.NUM_LOTE_CONTROL));
        p.Add("COD_INCOTERM", Nulo(dto.COD_INCOTERM));
        p.Add("COD_TIPO_DESCUENTO", dto.COD_TIPO_DESCUENTO);
        p.Add("COD_USUARIO", codUsuario);
        p.Add("COD_ESTACION", codEstacion);
        var fila = await conn.QueryFirstAsync<decimal>("PROC_FINANZAS_REGISTRO_VENTAS_GUARDAR", p, commandType: CommandType.StoredProcedure);
        return fila;
    }

    public async Task EliminarAsync(decimal numRegistro)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_ELIMINAR", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure);
    }

    public async Task<int> GuardarLineaAsync(RegistroVentaLineaGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<int>("PROC_FINANZAS_REGISTRO_VENTAS_DETALLE_GUARDAR", new
        {
            dto.NUM_REGISTRO, NUM_SECUENCIA = dto.NUM_SECUENCIA ?? 0, dto.COD_PRODUCTO, DES_PRODUCTO_COMPROBANTE = Nulo(dto.DES_PRODUCTO_COMPROBANTE), dto.CAN_PRODUCTO, COD_UNIDAD_MEDIDA = Nulo(dto.COD_UNIDAD_MEDIDA),
            dto.PRE_UNITARIO, dto.TAS_DESCUENTO, dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA_PEDIDO_COMERCIAL, COD_TIPO_OPERACION_PEDIDO = Nulo(dto.COD_TIPO_OPERACION_PEDIDO), dto.VAL_DESCUENTO, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion
        }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RegistroVentaPedido>> PedidosAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaPedido>("PROC_FINANZAS_REGISTRO_VENTAS_PEDIDOS", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task<IEnumerable<RegistroVentaPedido>> PedidosDisponiblesAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaPedido>("PROC_FINANZAS_REGISTRO_VENTAS_PEDIDOS_DISPONIBLES", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task<IEnumerable<RegistroVentaPedidoLinea>> PedidosLineasAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaPedidoLinea>("PROC_FINANZAS_REGISTRO_VENTAS_PEDIDOS_LINEAS", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task PedidoAsociarAsync(decimal numRegistro, RegistroVentaPedidoAsociarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_PEDIDO_ASOCIAR",
            new { NUM_REGISTRO = numRegistro, COD_CLASE_OPERACION = Nulo(dto.COD_CLASE_OPERACION) ?? "PEDBN", dto.COD_TIPO_OPERACION, dto.NUM_PEDIDO_COMERCIAL, COD_USUARIO_REGISTRO = codUsuario, COD_ESTACION_REGISTRO = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task PedidoDesasociarAsync(decimal numRegistro, string codClase, string codTipo, decimal numPedido)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_PEDIDO_DESASOCIAR",
            new { NUM_REGISTRO = numRegistro, COD_CLASE_OPERACION = codClase, COD_TIPO_OPERACION = codTipo, NUM_PEDIDO_COMERCIAL = numPedido }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RegistroVentaAnticipo>> AnticiposAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaAnticipo>("PROC_FINANZAS_REGISTRO_VENTAS_ANTICIPOS", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task<IEnumerable<RegistroVentaAnticipo>> AnticiposDisponiblesAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaAnticipo>("PROC_FINANZAS_REGISTRO_VENTAS_ANTICIPOS_DISPONIBLES", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task AnticipoAsociarAsync(decimal numRegistro, decimal numAnticipo, string codUsuario, string codEstacion)
    { using var conn = _db.CreateConnection(); await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_ANTICIPO_ASOCIAR", new { NUM_REGISTRO = numRegistro, NUM_REGISTRO_ANTICIPO = numAnticipo, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure); }

    public async Task AnticipoQuitarAsync(decimal numRegistro, decimal numAnticipo)
    { using var conn = _db.CreateConnection(); await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_ANTICIPO_QUITAR", new { NUM_REGISTRO = numRegistro, NUM_REGISTRO_ANTICIPO = numAnticipo }, commandType: CommandType.StoredProcedure); }

    public async Task<IEnumerable<RegistroVentaGuia>> GuiasAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaGuia>("PROC_FINANZAS_REGISTRO_VENTAS_GUIAS", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task<IEnumerable<RegistroVentaGuiaLinea>> GuiaLineasAsync(decimal numRegistro, decimal numMovimiento)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaGuiaLinea>("PROC_FINANZAS_REGISTRO_VENTAS_GUIA_LINEAS", new { NUM_REGISTRO = numRegistro, NUM_MOVIMIENTO_ALMACEN = numMovimiento }, commandType: CommandType.StoredProcedure); }

    /// <summary>Trae varias lineas de guias en una sola transaccion: si una falla no queda ninguna.</summary>
    public async Task<int> GuiaTraerAsync(decimal numRegistro, RegistroVentaGuiaTraerDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        if (conn.State != ConnectionState.Open) conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            foreach (var l in dto.Lineas)
                await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_GUIA_TRAER",
                    new { NUM_REGISTRO = numRegistro, l.NUM_MOVIMIENTO_ALMACEN, l.NUM_SECUENCIA_MOVIMIENTO, CAN_PRODUCTO = l.CAN_PRODUCTO, l.PRE_UNITARIO, l.TAS_DESCUENTO, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion },
                    tx, commandType: CommandType.StoredProcedure);
            tx.Commit();
            return dto.Lineas.Count;
        }
        catch { tx.Rollback(); throw; }
    }

    public async Task<IEnumerable<RegistroVentaFacturaAfectable>> FacturasAfectablesAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); return await conn.QueryAsync<RegistroVentaFacturaAfectable>("PROC_FINANZAS_REGISTRO_VENTAS_FACTURAS_AFECTABLES", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task FacturaAfectadaAsociarAsync(decimal numRegistro, RegistroVentaFacturaAfectadaDto dto, string codUsuario, string codEstacion)
    { using var conn = _db.CreateConnection(); await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_FACTURA_AFECTADA_ASOCIAR", new { NUM_REGISTRO = numRegistro, dto.NUM_REGISTRO_ORIGEN, dto.COD_TIPO_NOTA, dto.DES_SUSTENTO_NOTA, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure); }

    public async Task FacturaAfectadaQuitarAsync(decimal numRegistro)
    { using var conn = _db.CreateConnection(); await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_FACTURA_AFECTADA_QUITAR", new { NUM_REGISTRO = numRegistro }, commandType: CommandType.StoredProcedure); }

    public async Task EliminarLineaAsync(decimal numRegistro, int numSecuencia)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_DETALLE_ELIMINAR", new { NUM_REGISTRO = numRegistro, NUM_SECUENCIA = numSecuencia }, commandType: CommandType.StoredProcedure);
    }

    public async Task<string?> EmitirAsync(decimal numRegistro, short? serie, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<string>("PROC_FINANZAS_REGISTRO_VENTAS_EMITIR",
            new { NUM_REGISTRO = numRegistro, NUM_SERIE_COMPROBANTE = serie, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task AnularAsync(decimal numRegistro, string justificacion, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_FINANZAS_REGISTRO_VENTAS_ANULAR",
            new { NUM_REGISTRO = numRegistro, DES_JUSTIFICACION = justificacion, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task<decimal> DesdePedidoAsync(RegistroVentaDesdePedidoDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<decimal>("PROC_FINANZAS_REGISTRO_VENTAS_DESDE_PEDIDO", new { dto.COD_TIPO_OPERACION_PEDIDO, dto.NUM_PEDIDO_COMERCIAL, COD_TIPO_COMPROBANTE_PAGO = Nulo(dto.COD_TIPO_COMPROBANTE_PAGO), COD_TIPO_OPERACION = Nulo(dto.COD_TIPO_OPERACION), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task<decimal> CrearNotaAsync(decimal numOrigen, RegistroVentaNotaDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<decimal>("PROC_FINANZAS_REGISTRO_VENTAS_NOTA_CREAR", new { NUM_REGISTRO_ORIGEN = numOrigen, dto.COD_TIPO_COMPROBANTE_PAGO, dto.COD_TIPO_NOTA, dto.DES_SUSTENTO_NOTA, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RegistroVentaBusqueda>> BuscarClientesAsync(string texto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<RegistroVentaBusqueda>(
            "SELECT TOP 30 CONVERT(NVARCHAR(30), COD_ENTIDAD) AS Id, ISNULL(NULLIF(DES_NOMBRE_COMPLETO, N''), DES_COMERCIAL) + ISNULL(N' - ' + NUM_DOCUMENTO_IDENTIDAD, N'') AS Texto, NUM_DOCUMENTO_IDENTIDAD AS Extra " +
            "FROM ESTANDAR.ENTIDADES WHERE DES_NOMBRE_COMPLETO LIKE @t OR DES_COMERCIAL LIKE @t OR NUM_DOCUMENTO_IDENTIDAD LIKE @t ORDER BY DES_NOMBRE_COMPLETO", new { t = "%" + texto.Trim() + "%" });
    }

    public async Task<IEnumerable<RegistroVentaBusqueda>> BuscarProductosAsync(string texto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<RegistroVentaBusqueda>(
            "SELECT TOP 30 COD_PRODUCTO AS Id, COD_PRODUCTO + N' - ' + ISNULL(DES_PRODUCTO, N'') AS Texto, COD_UNIDAD_MEDIDA AS Extra FROM ESTANDAR.PRODUCTOS WHERE COD_PRODUCTO LIKE @t OR DES_PRODUCTO LIKE @t ORDER BY DES_PRODUCTO", new { t = "%" + texto.Trim() + "%" });
    }

    private static string? Nulo(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
