using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>POS restaurante (script 228): la cuenta de la mesa vive en COMERCIAL.PEDIDOS_COMERCIALES / _DETALLE. Los errores de negocio (THROW) vuelven como excepción con su mensaje.</summary>
public class PosRepository : IPosRepository
{
    private readonly IDbConnectionFactory _db;
    public PosRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;

    public async Task<PosSesion> SesionAsync(string codUsuario, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosSesion>("PROC_COMERCIAL_POS_SESION", new { COD_USUARIO = codUsuario, AHORA = ahora }, commandType: SP);
    }

    public async Task ValidaMesaAsync(short mesa, string? codSucursal, string? codZona)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_MESA_VALIDA", new { NUM_UNIDAD_COMERCIAL = mesa, COD_SUCURSAL = codSucursal, COD_ZONIFICACION = codZona }, commandType: SP);
    }

    public async Task<IEnumerable<PosMesa>> MesasAsync(string? codSucursal, string? codZona = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosMesa>("PROC_COMERCIAL_POS_MESAS", new { COD_SUCURSAL = string.IsNullOrWhiteSpace(codSucursal) ? null : codSucursal.Trim(), COD_ZONIFICACION = string.IsNullOrWhiteSpace(codZona) ? null : codZona.Trim() }, commandType: SP);
    }

    /// <summary>La carpeta de las fotos de productos: la ruta de archivos (ENTORNO.PATHFILES) elegida en la configuracion general.</summary>
    public async Task<IEnumerable<PosContenidoMesa>> ContenidoAsync(string? codSucursal, string? codZona)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosContenidoMesa>("PROC_COMERCIAL_POS_CONTENIDO", new { COD_SUCURSAL = string.IsNullOrWhiteSpace(codSucursal) ? null : codSucursal.Trim(), COD_ZONIFICACION = string.IsNullOrWhiteSpace(codZona) ? null : codZona.Trim() }, commandType: SP);
    }

    public async Task<string?> RutaImagenesAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<string>("SELECT TOP 1 CASE WHEN s.COD_IP IS NULL THEN p.DES_KEY_PATHFILE ELSE N'\\\\' + TRIM(s.COD_IP) + p.DES_KEY_PATHFILE END FROM ESTANDAR.CONFIGURACION_GENERAL g JOIN ENTORNO.PATHFILES p ON p.COD_KEY_PATHFILE = g.COD_KEY_PATHFILE_IMAGENES_PRODUCTO LEFT JOIN ENTORNO.SERVIDORES s ON s.COD_KEY_SERVIDOR = p.COD_KEY_SERVIDOR");
    }

    public async Task<PosSesion> AperturarCajaAsync(string codUsuario, decimal saldoInicial, string codEstacion, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosSesion>("PROC_COMERCIAL_POS_CAJA_APERTURA", new { COD_USUARIO = codUsuario, VAL_SALDO_INICIAL = saldoInicial, COD_ESTACION = codEstacion, AHORA = ahora }, commandType: SP);
    }

    public async Task<PosArqueo> ArqueoAsync(string codUsuario, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_ARQUEO", new { COD_USUARIO = codUsuario, AHORA = ahora }, commandType: SP);
        return new PosArqueo { Resumen = await g.ReadFirstAsync<PosArqueoResumen>(), Medios = (await g.ReadAsync<PosArqueoMedio>()).ToList() };
    }

    public async Task<PosEnvioDatos> EnvioDatosAsync(string codUsuario, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_ENVIO_DATOS", new { COD_USUARIO = codUsuario, AHORA = ahora }, commandType: SP);
        return new PosEnvioDatos
        {
            Caja = await g.ReadFirstAsync<PosEnvioCaja>(), Cajas = (await g.ReadAsync<PosEnvioCajaDestino>()).ToList(), Cuentas = (await g.ReadAsync<PosEnvioCuentaDestino>()).ToList(),
            PorRecibir = (await g.ReadAsync<PosEnvioPorRecibir>()).ToList(), Movimientos = (await g.ReadAsync<PosEnvioMovimiento>()).ToList()
        };
    }

    public async Task<int> EnviarEfectivoAsync(string codUsuario, PosEnvioDto dto, string codEstacion, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { COD_USUARIO = codUsuario, COD_CAJA_DESTINO = dto.COD_CAJA_DESTINO, COD_BANCO_DESTINO = dto.COD_BANCO_DESTINO, NUM_CUENTA_BANCARIA_DESTINO = dto.NUM_CUENTA_BANCARIA_DESTINO,
            VAL_IMPORTE = dto.VAL_IMPORTE, DES_MOTIVO = dto.DES_MOTIVO ?? "", COD_ESTACION = codEstacion, AHORA = ahora });
        p.Add("NUM_ENVIO", dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_ENVIO_ENVIAR", p, commandType: SP);
        return p.Get<int>("NUM_ENVIO");
    }

    public async Task ConfirmarEnvioAsync(string codUsuario, int numEnvio, string codEstacion, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_ENVIO_CONFIRMAR", new { COD_USUARIO = codUsuario, NUM_ENVIO = numEnvio, COD_ESTACION = codEstacion, AHORA = ahora }, commandType: SP);
    }

    public async Task RechazarEnvioAsync(string codUsuario, int numEnvio, string motivo, string codEstacion, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_ENVIO_RECHAZAR", new { COD_USUARIO = codUsuario, NUM_ENVIO = numEnvio, DES_MOTIVO_RESPUESTA = motivo, COD_ESTACION = codEstacion, AHORA = ahora }, commandType: SP);
    }

    public async Task<PosCierreCajaResultado> CerrarCajaAsync(string codUsuario, PosCierreCajaDto dto, string codEstacion, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosCierreCajaResultado>("PROC_COMERCIAL_POS_CAJA_CIERRE", new
        {
            COD_USUARIO = codUsuario, VAL_CONTADO = dto.VAL_CONTADO,
            CONTEO = dto.CONTEO.Count == 0 ? null : JsonSerializer.Serialize(dto.CONTEO),
            DECLARADOS = dto.DECLARADOS.Count == 0 ? null : JsonSerializer.Serialize(dto.DECLARADOS),
            DES_OBSERVACION = dto.DES_OBSERVACION, COD_ESTACION = codEstacion, AHORA = ahora
        }, commandType: SP);
    }

    public async Task<PosArqueoGuardado?> ArqueoGuardadoAsync(int numArqueo)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_ARQUEO_SHOWBYID", new { NUM_ARQUEO = numArqueo }, commandType: SP);
        var a = await g.ReadFirstOrDefaultAsync<PosArqueoGuardado>();
        if (a is not null) a.Medios = (await g.ReadAsync<PosArqueoMedio>()).ToList();
        return a;
    }

    public async Task<PosPlano?> PlanoAsync(string codSucursal, string codZona)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<PosPlano>("PROC_COMERCIAL_POS_PLANO", new { COD_SUCURSAL = codSucursal, COD_ZONIFICACION = codZona }, commandType: SP);
    }

    public async Task<IEnumerable<PosFamiliaVista>> FamiliasVistaAsync(short? numUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosFamiliaVista>("PROC_COMERCIAL_POS_FAMILIAS_VISTA", new { NUM_UNIDAD_COMERCIAL = numUnidadComercial }, commandType: SP);
    }

    public async Task<IEnumerable<PosCartaItem>> CartaAsync(short? numUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosCartaItem>("PROC_COMERCIAL_POS_CARTA", new { NUM_UNIDAD_COMERCIAL = numUnidadComercial }, commandType: SP);
    }

    public async Task<PosCuenta> CuentaAsync(short codUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_CUENTA_SHOWBYID", new { COD_UNIDAD_COMERCIAL = codUnidadComercial }, commandType: SP);
        return new PosCuenta { Cabecera = (await g.ReadAsync<PosCuentaCabecera>()).FirstOrDefault() ?? new PosCuentaCabecera { COD_UNIDAD_COMERCIAL = codUnidadComercial }, Lineas = (await g.ReadAsync<PosCuentaLinea>()).ToList() };
    }

    public async Task<PosComandaResultado> ComandaAsync(PosComandaDto dto, string codUsuario, string codEstacion)
    {
        var lineas = dto.Lineas.Select(l => new { COD_PRODUCTO = l.COD_PRODUCTO?.Trim(), l.CAN_PRODUCTO, DES_PREPARACION = string.IsNullOrWhiteSpace(l.DES_PREPARACION) ? null : l.DES_PREPARACION.Trim(), CAMBIOS = l.Cambios.Select(c => new { c.COD_PRODUCTO_COMBO, c.COD_PRODUCTO_CAMBIO }).ToList(), MODIFICADORES = l.Modificadores.Select(m => new { m.COD_GRUPO_MODIFICADOR, m.COD_MODIFICADOR }).ToList() });
        using var conn = _db.CreateConnection();
        var r = await conn.QueryFirstAsync<PosComandaResultado>("PROC_COMERCIAL_POS_COMANDA_GUARDAR",
            new { dto.COD_UNIDAD_COMERCIAL, LINEAS = JsonSerializer.Serialize(lineas), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_ENTIDAD_MOZO, dto.GRABAR_PENDIENTE, dto.CAN_PERSONAS }, commandType: SP);
        return r;
    }

    public async Task<int> PersonasAsync(short codUnidadComercial, short canPersonas, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<int>("PROC_COMERCIAL_POS_CUENTA_PERSONAS", new { COD_UNIDAD_COMERCIAL = codUnidadComercial, CAN_PERSONAS = canPersonas, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<int> EnviarPendientesAsync(short codUnidadComercial, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<int>("PROC_COMERCIAL_POS_CUENTA_ENVIAR_PENDIENTES", new { COD_UNIDAD_COMERCIAL = codUnidadComercial, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task AnularLineaAsync(PosLineaAnularDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_LINEA_ANULAR",
            new { dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION }, commandType: SP);
    }

    public async Task<IEnumerable<PosComboItem>> CombosAsync(short? numUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosComboItem>("PROC_COMERCIAL_POS_COMBOS", new { NUM_UNIDAD_COMERCIAL = numUnidadComercial }, commandType: SP);
    }

    public async Task<IEnumerable<PosComboCambioOpcion>> ComboCambiosAsync(short? numUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosComboCambioOpcion>("PROC_COMERCIAL_POS_COMBO_CAMBIOS", new { NUM_UNIDAD_COMERCIAL = numUnidadComercial }, commandType: SP);
    }

    public async Task LineaCambiarAsync(PosLineaCambiarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_LINEA_CAMBIAR", new { dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA, CAMBIOS = JsonSerializer.Serialize(dto.Cambios.Select(c => new { c.COD_PRODUCTO_COMBO, c.COD_PRODUCTO_CAMBIO })), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION }, commandType: SP);
    }

    public async Task<PosEscaneo?> EscanearAsync(string codigo, short? numUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<PosEscaneo>("PROC_COMERCIAL_POS_ESCANEAR", new { CODIGO = codigo, NUM_UNIDAD_COMERCIAL = numUnidadComercial }, commandType: SP);
    }

    public async Task<PosDescuentoResultado> DescuentoAsync(PosDescuentoDto dto, string? autorizaUsuario, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosDescuentoResultado>("PROC_COMERCIAL_POS_DESCUENTO_APLICAR",
            new { dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA, dto.COD_TIPO, dto.VAL_VALOR, dto.DES_MOTIVO, COD_USUARIO_AUTORIZA = autorizaUsuario, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION }, commandType: SP);
    }

    /// <summary>Hash de la clave de un usuario activo (para verificar al supervisor que autoriza un descuento); null si no existe.</summary>
    public async Task<string?> HashUsuarioAsync(string codUsuario)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<string?>("SELECT COD_PASSWORD FROM SEGURIDAD.USUARIOS WHERE COD_USUARIO = @codUsuario AND COD_ESTADO = 1", new { codUsuario });
    }

    public async Task<IEnumerable<PosModificadorOpcion>> ModificadoresAsync(short? numUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosModificadorOpcion>("PROC_COMERCIAL_POS_MODIFICADORES", new { NUM_UNIDAD_COMERCIAL = numUnidadComercial }, commandType: SP);
    }

    public async Task<IEnumerable<PosObservacionRapida>> ObservacionesRapidasAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosObservacionRapida>("PROC_COMERCIAL_POS_OBSERVACIONES_RAPIDAS", commandType: SP);
    }

    public async Task AplicarModificadoresAsync(PosLineaModificadoresDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var mods = JsonSerializer.Serialize(dto.Modificadores.Select(m => new { m.COD_GRUPO_MODIFICADOR, m.COD_MODIFICADOR }));
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_MODIFICADORES_APLICAR",
            new { dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION, dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA, MODIFICADORES = mods, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, VALIDAR_ESTADO = true }, commandType: SP);
    }

    public async Task<PosModConfig> ModConfigAsync()
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_MODIFICADORES_CONFIG", commandType: SP);
        return new PosModConfig { Grupos = (await g.ReadAsync<PosModGrupo>()).ToList(), Opciones = (await g.ReadAsync<PosModOpcion>()).ToList(), Asignaciones = (await g.ReadAsync<PosModAsignacion>()).ToList(), Observaciones = (await g.ReadAsync<PosModObservacion>()).ToList() };
    }

    public async Task<PosCargosEstadosConfig> CargosEstadosConfigAsync()
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_CARGOS_ESTADOS_CONFIG", commandType: SP);
        return new PosCargosEstadosConfig { Cargos = (await g.ReadAsync<PosCargoEstadoCargo>()).ToList(), Procesos = (await g.ReadAsync<PosCargoEstadoProceso>()).ToList(), Estados = (await g.ReadAsync<PosEstadoVisible>()).ToList(), Asignaciones = (await g.ReadAsync<PosCargoEstadoAsignacion>()).ToList() };
    }

    public async Task<int> CargosEstadosGuardarAsync(List<PosCargoEstadoAsignacion> asignaciones, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<int>("PROC_COMERCIAL_POS_CARGOS_ESTADOS_GUARDAR", new { ASIGNACIONES = JsonSerializer.Serialize(asignaciones), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<PosModConfigGuardado> ModConfigGuardarAsync(PosModConfig cfg)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosModConfigGuardado>("PROC_COMERCIAL_POS_MODIFICADORES_CONFIG_GUARDAR", new
        {
            GRUPOS = JsonSerializer.Serialize(cfg.Grupos), OPCIONES = JsonSerializer.Serialize(cfg.Opciones),
            ASIGNACIONES = JsonSerializer.Serialize(cfg.Asignaciones.Select(a => new { a.COD_GRUPO_MODIFICADOR, a.COD_GRUPO_PRODUCTO, a.COD_FAMILIA_PRODUCTO, a.COD_SUB_FAMILIA_PRODUCTO, a.COD_PRODUCTO })),
            OBSERVACIONES = JsonSerializer.Serialize(cfg.Observaciones)
        }, commandType: SP);
    }

    public async Task<IEnumerable<PosTipoUnidadIcono>> TiposUnidadIconosAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosTipoUnidadIcono>("SELECT COD_TIPO_UNIDAD_COMERCIAL, IMG_PICTURE FROM COMERCIAL.TIPOS_UNIDAD_COMERCIAL WHERE IMG_PICTURE IS NOT NULL");
    }

    public async Task<IEnumerable<PosFormaPago>> FormasPagoAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosFormaPago>("PROC_COMERCIAL_POS_FORMAS_PAGO", commandType: SP);
    }

    public async Task<IEnumerable<PosCliente>> BuscarClientesAsync(string buscar)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosCliente>("PROC_COMERCIAL_POS_CLIENTE_BUSCAR", new { BUSCAR = buscar }, commandType: SP);
    }

    public async Task<PosCliente> GuardarClienteAsync(PosClienteGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosCliente>("PROC_COMERCIAL_POS_CLIENTE_GUARDAR", new { dto.COD_TIPO_DOCUMENTO_IDENTIDAD, dto.NUM_DOCUMENTO_IDENTIDAD, dto.DES_NOMBRE_COMPLETO, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<PosCobroResultado> CobrarAsync(PosCobrarDto dto, string? codCaja, string codUsuario, string codEstacion)
    {
        var pagos = dto.Pagos.Select(p => new { p.COD_FORMA_PAGO, p.VAL_IMPORTE, p.VAL_RECIBIDO, DES_REFERENCIA = string.IsNullOrWhiteSpace(p.DES_REFERENCIA) ? null : p.DES_REFERENCIA.Trim() });
        using var conn = _db.CreateConnection();
        using var m = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_COBRAR",
            new { dto.COD_UNIDAD_COMERCIAL, PAGOS = JsonSerializer.Serialize(pagos), COD_CAJA = codCaja, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion,
                COD_TIPO_COMPROBANTE_PAGO = string.IsNullOrWhiteSpace(dto.COD_TIPO_COMPROBANTE_PAGO) ? null : dto.COD_TIPO_COMPROBANTE_PAGO.Trim(), dto.COD_ENTIDAD_CLIENTE, dto.VAL_PROPINA, dto.FLG_POR_CONSUMO }, commandType: SP);
        var r = await m.ReadFirstAsync<PosCobroResultado>();
        r.Pagos = (await m.ReadAsync<PosCobroPagoResultado>()).ToList();
        return r;
    }

    public async Task ReabrirCobroAsync(PosCobroReabrirDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_COBRO_REABRIR",
            new { dto.NUM_PEDIDO_COMERCIAL, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION }, commandType: SP);
    }

    public async Task<IEnumerable<PosPreparacionProceso>> PreparacionProcesosAsync(string codUsuario, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosPreparacionProceso>("PROC_COMERCIAL_POS_PREPARACION_PROCESOS", new { AHORA = ahora, COD_USUARIO = codUsuario }, commandType: SP);
    }

    public async Task<IEnumerable<PosPreparacionLinea>> PreparacionAsync(string codUsuario, string codProceso, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosPreparacionLinea>("PROC_COMERCIAL_POS_PREPARACION", new { AHORA = ahora, COD_USUARIO = codUsuario, COD_PROCESO = codProceso }, commandType: SP);
    }

    /// <summary>Los estados de linea que ve el usuario en un proceso del tablero (segun sus cargos: COMERCIAL.POS_CARGOS_ESTADOS: cargo + proceso + estado).</summary>
    public async Task<IEnumerable<PosEstadoVisible>> EstadosVisiblesAsync(string codUsuario, string codProceso)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosEstadoVisible>("PROC_COMERCIAL_POS_PREPARACION_ESTADOS", new { COD_USUARIO = codUsuario, COD_PROCESO = codProceso }, commandType: SP);
    }

    public async Task<PosPropinaConfig> PropinaAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<PosPropinaConfig>(
            "SELECT TOP 1 COD_PRODUCTO = P.COD_PRODUCTO, DES_PRODUCTO = P.DES_PRODUCTO FROM ESTANDAR.CONFIGURACION_GENERAL C JOIN ESTANDAR.PRODUCTOS P ON P.COD_PRODUCTO = C.COD_PRODUCTO_PROPINA_MOZO")
            ?? new PosPropinaConfig();
    }

    public async Task<PosDashboard> DashboardAsync(string? codSucursal, DateTime? desde, DateTime? hasta, string? codTurno, string? codMoneda)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_DASHBOARD", new { COD_SUCURSAL = string.IsNullOrWhiteSpace(codSucursal) ? null : codSucursal.Trim(), FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, COD_TURNO = string.IsNullOrWhiteSpace(codTurno) ? null : codTurno.Trim(), COD_MONEDA = string.IsNullOrWhiteSpace(codMoneda) ? "PEN" : codMoneda.Trim().ToUpperInvariant() }, commandType: SP);
        return new PosDashboard
        {
            Kpis = (await g.ReadAsync<PosDashKpi>()).ToList(), DiasTurnos = (await g.ReadAsync<PosDashDiaTurno>()).ToList(), Horas = (await g.ReadAsync<PosDashHora>()).ToList(),
            Grupos = (await g.ReadAsync<PosDashGrupo>()).ToList(), FormasPago = (await g.ReadAsync<PosDashFormaPago>()).ToList(), Mozos = (await g.ReadAsync<PosDashMozo>()).ToList(),
            PropinasDia = (await g.ReadAsync<PosDashPropinaDia>()).ToList(), Tipos = (await g.ReadAsync<PosDashTipo>()).ToList(), Turnos = (await g.ReadAsync<PosDashTurno>()).ToList()
        };
    }

    public async Task<PosVentasPorProducto> ProductosVendidosAsync(PosProductosFiltro f)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_PRODUCTOS_VENDIDOS", new
        {
            COD_SUCURSAL = string.IsNullOrWhiteSpace(f.Sucursal) ? null : f.Sucursal.Trim(), FEC_DESDE = f.Desde?.Date, FEC_HASTA = f.Hasta?.Date, COD_TURNO = string.IsNullOrWhiteSpace(f.Turno) ? null : f.Turno.Trim(),
            HOR_DESDE = f.HorDesde, HOR_HASTA = f.HorHasta, COD_MONEDA = string.IsNullOrWhiteSpace(f.Moneda) ? "PEN" : f.Moneda.Trim().ToUpperInvariant(), TIPO_PEDIDO = f.Tipo,
            COD_GRUPO_PRODUCTO = f.Grupo, COD_FAMILIA_PRODUCTO = f.Familia, COD_SUB_FAMILIA_PRODUCTO = f.Subfamilia
        }, commandType: SP);
        return new PosVentasPorProducto
        {
            Totales = (await g.ReadAsync<PosPvTotal>()).ToList(), DiasTurnos = (await g.ReadAsync<PosPvDiaTurno>()).ToList(), Horas = (await g.ReadAsync<PosPvHora>()).ToList(),
            Grupos = (await g.ReadAsync<PosPvGrupo>()).ToList(), Productos = (await g.ReadAsync<PosPvProducto>()).ToList(), Turnos = (await g.ReadAsync<PosDashTurno>()).ToList()
        };
    }

    public async Task<PosVpResultado> VentasPropinasAsync(PosVpFiltro f)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_VENTAS_PROPINAS", new
        {
            COD_SUCURSAL = string.IsNullOrWhiteSpace(f.Sucursal) ? null : f.Sucursal.Trim(), FEC_DESDE = f.Desde?.Date, FEC_HASTA = f.Hasta?.Date, COD_TURNO = string.IsNullOrWhiteSpace(f.Turno) ? null : f.Turno.Trim(),
            HOR_DESDE = f.HorDesde, HOR_HASTA = f.HorHasta, COD_MONEDA = string.IsNullOrWhiteSpace(f.Moneda) ? "PEN" : f.Moneda.Trim().ToUpperInvariant(), COD_TIPO_UNIDAD_COMERCIAL = f.TipoUnidad, COD_MOZO = f.Mozo
        }, commandType: SP);
        return new PosVpResultado
        {
            Totales = (await g.ReadAsync<PosVpTotal>()).ToList(), Mozos = (await g.ReadAsync<PosVpFila>()).ToList(), Tipos = (await g.ReadAsync<PosVpFila>()).ToList(), Cruce = (await g.ReadAsync<PosVpCruce>()).ToList(),
            DiasTurnos = (await g.ReadAsync<PosVpDiaTurno>()).ToList(), Horas = (await g.ReadAsync<PosVpHora>()).ToList(), Turnos = (await g.ReadAsync<PosDashTurno>()).ToList()
        };
    }

    public async Task<PosPropReglas> PropinasReglasAsync(string? codSucursal = null)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_PROPINAS_REGLAS_SHOW", new { COD_SUCURSAL = codSucursal }, commandType: SP);
        var r = await g.ReadFirstAsync<PosPropReglas>(); r.Cargos = (await g.ReadAsync<PosPropCargo>()).ToList(); return r;
    }

    public async Task PropinasReglasGuardarAsync(PosPropReglas r, string codUsuario, string codEstacion, string? codSucursal = null)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_PROPINAS_REGLAS_GUARDAR", new
        {
            r.TAS_MOZO, r.TAS_EMPRESA, r.FLG_MOZO_SALDO, r.VAL_PUNTOS_MOZO, r.COD_PERIODICIDAD, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, COD_SUCURSAL = codSucursal,
            CARGOS = JsonSerializer.Serialize(r.Cargos.Select(c => new { c.COD_CARGO, c.FLG_PARTICIPA, c.COD_MODO, c.VAL_VALOR }))
        }, commandType: SP);
    }

    public async Task PropinasReglasQuitarAsync(string codSucursal)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_PROPINAS_REGLAS_QUITAR", new { COD_SUCURSAL = codSucursal }, commandType: SP);
    }

    public async Task<PosPropPeriodo> PropinasPeriodoSugeridoAsync(string codUsuario, DateTime? hoy = null)
    {
        using var conn = _db.CreateConnection();
        var s = await conn.QueryFirstAsync<PosSesion>("PROC_COMERCIAL_POS_SESION", new { COD_USUARIO = codUsuario, AHORA = (DateTime?)null }, commandType: SP);
        var p = await conn.QueryFirstAsync<PosPropPeriodo>("PROC_COMERCIAL_POS_PROPINAS_PERIODO_SUGERIDO", new { COD_SUCURSAL = s.FLG_PERMITIDO ? s.COD_SUCURSAL : null, HOY = hoy?.Date }, commandType: SP);
        p.COD_TURNO = s.FLG_PERMITIDO ? s.COD_TURNO : null;
        return p;
    }

    public async Task<PosPropVistaPrevia> PropinasVistaPreviaAsync(string codUsuario, DateTime? desde, DateTime? hasta, string? turno)
    {
        using var conn = _db.CreateConnection();
        // la sucursal y la caja son las del cajero (si puede usar el POS); el efectivo disponible se muestra para avisar antes de liquidar
        var s = await conn.QueryFirstAsync<PosSesion>("PROC_COMERCIAL_POS_SESION", new { COD_USUARIO = codUsuario, AHORA = (DateTime?)null }, commandType: SP);
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_PROPINAS_VISTA_PREVIA", new { COD_SUCURSAL = s.FLG_PERMITIDO ? s.COD_SUCURSAL : null, FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, COD_TURNO = string.IsNullOrWhiteSpace(turno) ? null : turno.Trim(), COD_MONEDA = "PEN" }, commandType: SP);
        var v = new PosPropVistaPrevia { Resumen = await g.ReadFirstAsync<PosPropResumen>(), Personas = (await g.ReadAsync<PosPropPersona>()).ToList() };
        if (s.FLG_PERMITIDO && s.FLG_CAJA_APERTURADA && !string.IsNullOrEmpty(s.COD_CAJA)) { v.COD_CAJA = s.COD_CAJA; v.VAL_EFECTIVO_CAJA = await conn.ExecuteScalarAsync<decimal?>("SELECT dbo.FNC_COMERCIAL_POS_EFECTIVO_CAJA(@c)", new { c = s.COD_CAJA }); }
        return v;
    }

    public async Task<int> PropinasLiquidarAsync(string codUsuario, PosPropLiquidarDto dto, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { COD_USUARIO = codUsuario, FEC_DESDE = dto.Desde.Date, FEC_HASTA = dto.Hasta.Date, COD_TURNO = string.IsNullOrWhiteSpace(dto.Turno) ? null : dto.Turno.Trim(), COD_PERIODO = string.IsNullOrWhiteSpace(dto.Periodo) ? "DIA" : dto.Periodo.Trim(), COD_ESTACION = codEstacion });
        p.Add("NUM_LIQUIDACION", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_PROPINAS_LIQUIDAR", p, commandType: SP);
        return p.Get<int>("NUM_LIQUIDACION");
    }

    public async Task<PosPropHistorial> PropinasHistorialAsync(DateTime? desde, DateTime? hasta, int? numLiquidacion)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_PROPINAS_HISTORIAL", new { FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, NUM_LIQUIDACION = numLiquidacion }, commandType: SP);
        return new PosPropHistorial { Liquidaciones = (await g.ReadAsync<PosPropLiquidacion>()).ToList(), Detalle = (await g.ReadAsync<PosPropPersonaLiq>()).ToList() };
    }

    public async Task<PosCajaTurnosResultado> CajaTurnosAsync(PosCajaTurnosFiltro f)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_CAJA_TURNOS", new { COD_SUCURSAL = f.Sucursal, COD_CAJA = f.Caja, FEC_DESDE = f.Desde?.Date, FEC_HASTA = f.Hasta?.Date, COD_TURNO = f.Turno, SOLO_DIFERENCIAS = f.SoloDiferencias, AHORA = f.Ahora }, commandType: SP);
        return new PosCajaTurnosResultado { Turnos = (await g.ReadAsync<PosCajaTurno>()).ToList(), Medios = (await g.ReadAsync<PosCajaMedio>()).ToList(), TurnosFiltro = (await g.ReadAsync<PosDashTurno>()).ToList(), Cajas = (await g.ReadAsync<PosCajaLista>()).ToList() };
    }

    public async Task<PosCajaTurnoDetalle> CajaTurnoDetalleAsync(string codCaja, DateTime fecCierre, string codTurno, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_CAJA_TURNO_DETALLE", new { COD_CAJA = codCaja, FEC_CIERRE = fecCierre.Date, COD_TURNO = codTurno, AHORA = ahora }, commandType: SP);
        var d = new PosCajaTurnoDetalle { Medios = (await g.ReadAsync<PosCajaMedio>()).ToList(), Movimientos = (await g.ReadAsync<PosCajaMovimiento>()).ToList(), Arqueo = (await g.ReadAsync<PosCajaArqueo>()).FirstOrDefault(), ArqueoMedios = (await g.ReadAsync<PosCajaArqueoMedio>()).ToList() };
        d.Gastos = (await g.ReadAsync<PosCajaGasto>()).Where(x => x.NUM_GASTO != null).ToList(); d.Envios = (await g.ReadAsync<PosCajaEnvio>()).Where(x => x.NUM_ENVIO != null).ToList(); return d;
    }

    public async Task<List<PosGastoCategoria>> GastosCategoriasAsync(string codUsuario)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<PosGastoCategoria>("PROC_COMERCIAL_POS_GASTOS_CATEGORIAS_SHOW", new { COD_USUARIO = codUsuario }, commandType: SP)).ToList();
    }

    public async Task GastosCategoriasGuardarAsync(List<PosGastoCategoria> categorias, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_GASTOS_CATEGORIAS_GUARDAR", new { CATEGORIAS = JsonSerializer.Serialize(categorias.Select(c => new { c.COD_CATEGORIA, c.DES_CATEGORIA, c.VAL_TOPE_SIN_COMPROBANTE, c.NUM_ORDEN, c.FLG_ACTIVA, c.COD_TIPO_GASTO })), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<int> GastoRegistrarAsync(string codUsuario, PosGastoDto dto, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { COD_USUARIO = codUsuario, dto.COD_CATEGORIA, dto.DES_MOTIVO, dto.DES_PROVEEDOR, dto.VAL_IMPORTE, dto.COD_TIPO_COMPROBANTE, dto.NUM_COMPROBANTE, COD_ESTACION = codEstacion, dto.NUM_RUC_PROVEEDOR, dto.NUM_SERIE, dto.NUM_CORRELATIVO, dto.FEC_EMISION, dto.COD_AFECTACION_IGV, dto.COD_TIPO_GASTO });
        p.Add("NUM_GASTO", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_GASTOS_REGISTRAR", p, commandType: SP);
        return p.Get<int>("NUM_GASTO");
    }

    public async Task<int> GastoImagenAgregarAsync(int numGasto, string nombre, string tipoContenido, byte[] archivo, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { NUM_GASTO = numGasto, DES_NOMBRE = nombre, DES_TIPO_CONTENIDO = tipoContenido, IMG_ARCHIVO = archivo, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_IMAGEN", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_GASTOS_IMAGEN_AGREGAR", p, commandType: SP);
        return p.Get<int>("NUM_IMAGEN");
    }

    public async Task<(string Nombre, string Tipo, byte[] Archivo)?> GastoImagenAsync(int numImagen)
    {
        using var conn = _db.CreateConnection();
        var r = await conn.QueryFirstOrDefaultAsync<(int NUM_IMAGEN, string? DES_NOMBRE, string DES_TIPO_CONTENIDO, byte[] IMG_ARCHIVO)?>("PROC_COMERCIAL_POS_GASTOS_IMAGEN_GET", new { NUM_IMAGEN = numImagen }, commandType: SP);
        return r is null ? null : (r.Value.DES_NOMBRE ?? "comprobante", r.Value.DES_TIPO_CONTENIDO, r.Value.IMG_ARCHIVO);
    }

    public async Task<PosGastosListado> GastosListarAsync(string codUsuario, DateTime? desde, DateTime? hasta, bool soloPendientes)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_GASTOS_LISTAR", new { COD_USUARIO = codUsuario, FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, SOLO_PENDIENTES = soloPendientes }, commandType: SP);
        var l = new PosGastosListado { Gastos = (await g.ReadAsync<PosGasto>()).ToList(), Imagenes = (await g.ReadAsync<PosGastoImagen>()).ToList() };
        var x = await g.ReadFirstAsync<PosGastosListado>(); l.COD_CAJA = x.COD_CAJA; l.VAL_EFECTIVO_CAJA = x.VAL_EFECTIVO_CAJA; l.FLG_ES_ADMINISTRADOR = x.FLG_ES_ADMINISTRADOR; l.VAL_TOPE_COMPRAS = x.VAL_TOPE_COMPRAS; l.VAL_TOPE_SERVICIOS = x.VAL_TOPE_SERVICIOS; l.VAL_GASTADO_COMPRAS = x.VAL_GASTADO_COMPRAS; l.VAL_GASTADO_SERVICIOS = x.VAL_GASTADO_SERVICIOS; l.VAL_TOPE_HONORARIOS = x.VAL_TOPE_HONORARIOS; l.VAL_GASTADO_HONORARIOS = x.VAL_GASTADO_HONORARIOS; return l;
    }

    public async Task GastoAnularAsync(int numGasto, string motivo, string codUsuarioAdmin, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_GASTOS_ANULAR", new { NUM_GASTO = numGasto, DES_MOTIVO = motivo, COD_USUARIO_ADMIN = codUsuarioAdmin, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<List<PosGastoOperacion>> GastosOperacionesAsync(DateTime? fecha)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<PosGastoOperacion>("PROC_COMERCIAL_POS_GASTOS_OPERACIONES", new { FECHA = fecha?.Date }, commandType: SP)).ToList();
    }

    public async Task<List<PosGastoTope>> GastosTopesAsync()
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<PosGastoTope>("PROC_COMERCIAL_POS_GASTOS_TOPES_SHOW", commandType: SP)).ToList();
    }

    public async Task GastosTopesGuardarAsync(List<PosGastoTope> topes, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_GASTOS_TOPES_GUARDAR", new { TOPES = JsonSerializer.Serialize(topes.Select(t => new { t.COD_CAJA, t.VAL_TOPE_TURNO_COMPRAS, t.VAL_TOPE_TURNO_SERVICIOS, t.VAL_TOPE_TURNO_HONORARIOS })), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<List<PosRendicionPendiente>> RendicionPendientesAsync(string codUsuario, string? caja, DateTime? desde, DateTime? hasta, bool porPermisos = false)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<PosRendicionPendiente>("PROC_COMERCIAL_POS_RENDICION_PENDIENTES", new { COD_USUARIO = codUsuario, COD_CAJA = string.IsNullOrWhiteSpace(caja) ? null : caja, FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, FLG_REQUIERE_ADMIN = !porPermisos }, commandType: SP)).ToList();
    }

    public async Task<int> RendicionAprobarAsync(string codUsuario, PosRendicionAprobarDto dto, string codEstacion, bool porPermisos = false)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { COD_USUARIO = codUsuario, GASTOS = JsonSerializer.Serialize(dto.Gastos.Select(g => new { g.NUM_GASTO, g.COD_DOCUMENTO_SUSTENTO, g.DES_SUSTENTO })), dto.DES_OBSERVACION, COD_ESTACION = codEstacion, FLG_REQUIERE_ADMIN = !porPermisos });
        p.Add("NUM_RENDICION", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_RENDICION_APROBAR", p, commandType: SP);
        return p.Get<int>("NUM_RENDICION");
    }

    public async Task<PosRendicionesListado> RendicionesAsync(string codUsuario, DateTime? desde, DateTime? hasta, bool porPermisos = false)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_COMERCIAL_POS_RENDICION_LISTAR", new { COD_USUARIO = codUsuario, FEC_DESDE = desde?.Date, FEC_HASTA = hasta?.Date, FLG_REQUIERE_ADMIN = !porPermisos }, commandType: SP);
        return new PosRendicionesListado { Rendiciones = (await g.ReadAsync<PosRendicion>()).ToList(), Gastos = (await g.ReadAsync<PosRendicionGasto>()).ToList() };
    }

    public async Task RendicionAnularAsync(int numRendicion, string motivo, string codUsuario, string codEstacion, bool porPermisos = false)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_RENDICION_ANULAR", new { NUM_RENDICION = numRendicion, DES_MOTIVO = motivo, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, FLG_REQUIERE_ADMIN = !porPermisos }, commandType: SP);
    }

    /// <summary>Aprueba o desaprueba un gasto de la rendicion (1 a 1); con todos aprobados la rendicion queda aprobada.</summary>
    public async Task RendicionGastoAprobarAsync(int numRendicion, int numGasto, bool aprobar, string codUsuario, string codEstacion, bool porPermisos = false)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_RENDICION_COMPROBANTE_APROBAR", new { NUM_RENDICION = numRendicion, NUM_GASTO = numGasto, APROBAR = aprobar, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, FLG_REQUIERE_ADMIN = !porPermisos }, commandType: SP);
    }

    public async Task<IEnumerable<PosBilletajeMant>> BilletajeTodosAsync(string? codMoneda)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosBilletajeMant>("PROC_COMERCIAL_BILLETAJE_SEARCH", new { COD_MONEDA = string.IsNullOrWhiteSpace(codMoneda) ? null : codMoneda.Trim().ToUpperInvariant() }, commandType: SP);
    }

    public async Task<byte[]?> BilletajeImagenAsync(string codMoneda, decimal valDenominacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<byte[]?>("PROC_COMERCIAL_BILLETAJE_IMAGEN", new { COD_MONEDA = codMoneda, VAL_DENOMINACION = valDenominacion }, commandType: SP);
    }

    public async Task BilletajeGuardarAsync(PosBilletajeGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_BILLETAJE_GUARDAR", new { COD_MONEDA = dto.COD_MONEDA?.Trim().ToUpperInvariant(), dto.VAL_DENOMINACION, COD_TIPO = dto.COD_TIPO?.Trim().ToUpperInvariant(), dto.FLG_ACTIVO, dto.IMG_DENOMINACION, CAMBIA_IMAGEN = dto.CAMBIA_IMAGEN, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task BilletajeEliminarAsync(string codMoneda, decimal valDenominacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_BILLETAJE_ELIMINAR", new { COD_MONEDA = codMoneda.Trim().ToUpperInvariant(), VAL_DENOMINACION = valDenominacion }, commandType: SP);
    }

    public async Task<IEnumerable<PosBilletaje>> BilletajeAsync(string codMoneda)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosBilletaje>("PROC_COMERCIAL_POS_BILLETAJE", new { COD_MONEDA = codMoneda }, commandType: SP);
    }

    public async Task<IEnumerable<PosMozo>> MozosAsync(string codUsuario, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosMozo>("PROC_COMERCIAL_POS_MOZOS", new { COD_USUARIO = codUsuario, AHORA = ahora }, commandType: SP);
    }

    public async Task<IEnumerable<PosTipoContacto>> TiposContactoAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosTipoContacto>("PROC_COMERCIAL_POS_TIPOS_CONTACTO", commandType: SP);
    }

    public async Task<IEnumerable<PosContacto>> ClienteContactosAsync(decimal codEntidad)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosContacto>("PROC_COMERCIAL_POS_CLIENTE_CONTACTOS", new { COD_ENTIDAD = codEntidad }, commandType: SP);
    }

    public async Task ClienteContactosGuardarAsync(decimal codEntidad, PosContactosGuardarDto dto, string codUsuario, string codEstacion)
    {
        var json = JsonSerializer.Serialize(dto.Contactos.Select(c => new { c.COD_TIPO_MEDIO_CONTACTO, c.DAT_TIPO_MEDIO_CONTACTO }));
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_CLIENTE_CONTACTOS_GUARDAR", new { COD_ENTIDAD = codEntidad, CONTACTOS = json, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<IEnumerable<PosFamiliaSinProceso>> FamiliasSinProcesoAsync(string codUsuario, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosFamiliaSinProceso>("PROC_COMERCIAL_POS_FAMILIAS_SIN_PROCESO", new { AHORA = ahora, COD_USUARIO = codUsuario }, commandType: SP);
    }

    public async Task<IEnumerable<PosFacturacionFila>> FacturacionAsync(string codUsuario, DateTime? ahora = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosFacturacionFila>("PROC_COMERCIAL_POS_FACTURACION", new { AHORA = ahora, COD_USUARIO = codUsuario }, commandType: SP);
    }

    public async Task<IEnumerable<PosFamilia>> FamiliasCartaAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosFamilia>("PROC_COMERCIAL_POS_FAMILIAS_CARTA", commandType: SP);
    }

    public async Task PreparacionConfigGuardarAsync(PosPreparacionConfigDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_PREPARACION_CONFIG_GUARDAR", new { dto.COD_PROCESO, dto.NUM_SEGUNDOS_ACTUALIZA, dto.NUM_MIN_AMBAR, dto.NUM_MIN_ROJO, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<PosCuentaMoverResultado> CuentaMoverAsync(PosCuentaMoverDto dto, string codUsuario, string codEstacion)
    {
        string? lineas = dto.Lineas.Count == 0 ? null : JsonSerializer.Serialize(dto.Lineas.Select(l => new { l.NUM_SECUENCIA, l.CAN_PRODUCTO }));
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosCuentaMoverResultado>("PROC_COMERCIAL_POS_CUENTA_MOVER",
            new { dto.COD_UNIDAD_ORIGEN, dto.COD_UNIDAD_DESTINO, LINEAS = lineas, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task LineaObservacionAsync(PosLineaObservacionDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_LINEA_OBSERVACION", new { dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA, dto.DES_OBSERVACION, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION }, commandType: SP);
    }

    public async Task<IEnumerable<PosFormaCuenta>> FormasCuentasAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosFormaCuenta>("PROC_COMERCIAL_POS_FORMA_CUENTA_SEARCH", new { COD_SUCURSAL = (string?)null }, commandType: SP);
    }

    public async Task<IEnumerable<PosFormaCuentaCuenta>> FormasCuentasCuentasAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosFormaCuentaCuenta>("PROC_COMERCIAL_POS_FORMA_CUENTA_CUENTAS", commandType: SP);
    }

    public async Task<int> FormasCuentasGuardarAsync(List<PosFormaCuenta> filas, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var json = JsonSerializer.Serialize(filas.Select(f => new { f.COD_SUCURSAL, f.COD_FORMA_PAGO, f.COD_BANCO, f.NUM_CUENTA_BANCARIA }));
        return await conn.QueryFirstAsync<int>("PROC_COMERCIAL_POS_FORMA_CUENTA_REEMPLAZAR", new { FILAS = json, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<IEnumerable<PosDeliveryTarifa>> DeliveryTarifasAsync(string? codSucursal)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosDeliveryTarifa>("PROC_COMERCIAL_DELIVERY_TARIFAS", new { COD_SUCURSAL = string.IsNullOrWhiteSpace(codSucursal) ? null : codSucursal }, commandType: SP);
    }

    public async Task<int> DeliveryTarifasGuardarAsync(PosDeliveryTarifasDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var json = JsonSerializer.Serialize(dto.Tramos.Select(t => new { t.NUM_KM_DESDE, t.NUM_KM_HASTA, t.VAL_COSTO, t.VAL_COSTO_KM_ADICIONAL }));
        return await conn.QueryFirstAsync<int>("PROC_COMERCIAL_DELIVERY_TARIFAS_REEMPLAZAR", new { COD_SUCURSAL = string.IsNullOrWhiteSpace(dto.COD_SUCURSAL) ? null : dto.COD_SUCURSAL, TRAMOS = json, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<PosDeliveryUbicacion?> DeliveryUbicacionAsync(short codUnidadComercial)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<PosDeliveryUbicacion>("PROC_COMERCIAL_POS_DELIVERY_UBICACION", new { COD_UNIDAD_COMERCIAL = codUnidadComercial }, commandType: SP);
    }

    public async Task<PosDeliveryResultado> DeliveryAplicarAsync(PosDeliveryAplicarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstAsync<PosDeliveryResultado>("PROC_COMERCIAL_POS_DELIVERY_APLICAR", new { dto.COD_UNIDAD_COMERCIAL, dto.NUM_KM, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.NUM_LATITUD, dto.NUM_LONGITUD, DES_DIRECCION = string.IsNullOrWhiteSpace(dto.DES_DIRECCION) ? null : dto.DES_DIRECCION.Trim(), dto.QUITAR }, commandType: SP);
    }

    public async Task<IEnumerable<PosMotivoAnulacion>> MotivosAnulacionAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<PosMotivoAnulacion>("PROC_COMERCIAL_POS_MOTIVOS_ANULACION", commandType: SP);
    }

    public async Task LineaEstadoAsync(PosLineaEstadoDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        if (dto.NUM_COMPONENTE > 0)      // un componente de combo: su estado propio
            await conn.ExecuteAsync("PROC_COMERCIAL_POS_COMPONENTE_ESTADO", new { dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA, dto.NUM_COMPONENTE, dto.COD_ESTADO_ALIAS, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION, dto.COD_MOTIVO }, commandType: SP);
        else
        await conn.ExecuteAsync("PROC_COMERCIAL_POS_LINEA_ESTADO", new { dto.NUM_PEDIDO_COMERCIAL, dto.NUM_SECUENCIA, dto.COD_ESTADO_ALIAS, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion, dto.COD_CLASE_OPERACION, dto.COD_TIPO_OPERACION, dto.COD_MOTIVO }, commandType: SP);
    }

}
