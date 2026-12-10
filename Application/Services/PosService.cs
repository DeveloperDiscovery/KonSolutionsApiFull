using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services;

public class PosService : IPosService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(PosService);
    private readonly IPosRepository _repo;
    private readonly ErrorLogService _log;
    public PosService(IPosRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    private async Task<ApiResponse<T>> Run<T>(Func<Task<T>> f, string metodo)
    {
        try { return ApiResponse<T>.Ok(await f()); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, metodo); return ApiResponse<T>.Fail(ex.Message); }
    }

    /// <summary>Solo el cajero programado entra al POS: la sesion (cargo + programacion de ahora) dice la zona y la caja.</summary>
    private async Task<(PosSesion? Sesion, string? Error)> Guardia(string codUsuario)
    {
        var s = await _repo.SesionAsync(codUsuario);
        return s.FLG_PERMITIDO ? (s, null) : (null, s.DES_MOTIVO ?? "No puedes usar el POS.");
    }

    /// <summary>Para vender (comandas y cobros) la caja debe estar aperturada.</summary>
    private async Task<(PosSesion? Sesion, string? Error)> GuardiaVenta(string codUsuario)
    {
        var (s, err) = await Guardia(codUsuario);
        if (s is null) return (null, err);
        return s.FLG_CAJA_APERTURADA ? (s, null) : (null, "Abre la caja antes de vender.");
    }

    public Task<ApiResponse<PosSesion>> AperturarCajaAsync(PosAperturaCajaDto dto, string codUsuario, string codEstacion) =>
        Run(() => _repo.AperturarCajaAsync(codUsuario, dto.VAL_SALDO_INICIAL, codEstacion), nameof(AperturarCajaAsync));

    /// <summary>El arqueo del turno: lo que dice el sistema (la caja debe estar aperturada; el SP lo valida).</summary>
    public Task<ApiResponse<PosArqueo>> ArqueoAsync(string codUsuario) => Run(() => _repo.ArqueoAsync(codUsuario), nameof(ArqueoAsync));

    public Task<ApiResponse<PosEnvioDatos>> EnvioDatosAsync(string codUsuario) => Run(() => _repo.EnvioDatosAsync(codUsuario), nameof(EnvioDatosAsync));

    public Task<ApiResponse<int>> EnviarEfectivoAsync(string codUsuario, PosEnvioDto dto, string codEstacion) => Run(() => _repo.EnviarEfectivoAsync(codUsuario, dto, codEstacion), nameof(EnviarEfectivoAsync));

    public Task<ApiResponse<bool>> ConfirmarEnvioAsync(string codUsuario, int numEnvio, string codEstacion) =>
        Run(async () => { await _repo.ConfirmarEnvioAsync(codUsuario, numEnvio, codEstacion); return true; }, nameof(ConfirmarEnvioAsync));

    public Task<ApiResponse<bool>> RechazarEnvioAsync(string codUsuario, int numEnvio, string motivo, string codEstacion) =>
        Run(async () => { await _repo.RechazarEnvioAsync(codUsuario, numEnvio, motivo, codEstacion); return true; }, nameof(RechazarEnvioAsync));

    public Task<ApiResponse<PosCierreCajaResultado>> CerrarCajaAsync(PosCierreCajaDto dto, string codUsuario, string codEstacion) =>
        Run(() => _repo.CerrarCajaAsync(codUsuario, dto, codEstacion), nameof(CerrarCajaAsync));

    public async Task<ApiResponse<PosArqueoGuardado>> ArqueoGuardadoAsync(int numArqueo)
    {
        var r = await Run(() => _repo.ArqueoGuardadoAsync(numArqueo), nameof(ArqueoGuardadoAsync));
        if (!r.Success) return ApiResponse<PosArqueoGuardado>.Fail(r.Message ?? "No se pudo leer el arqueo.");
        return r.Data is null ? ApiResponse<PosArqueoGuardado>.Fail("El arqueo no existe.") : ApiResponse<PosArqueoGuardado>.Ok(r.Data);
    }

    public Task<ApiResponse<PosSesion>> SesionAsync(string codUsuario) => Run(() => _repo.SesionAsync(codUsuario), nameof(SesionAsync));

    public async Task<ApiResponse<IEnumerable<PosMesa>>> MesasAsync(string codUsuario)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosMesa>>.Fail(err!);
            var d = (await _repo.MesasAsync(s.COD_SUCURSAL, s.COD_ZONIFICACION)).ToList(); return ApiResponse<IEnumerable<PosMesa>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(MesasAsync)); return ApiResponse<IEnumerable<PosMesa>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosContenidoMesa>>> ContenidoAsync(string codUsuario)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosContenidoMesa>>.Fail(err!);
            var d = (await _repo.ContenidoAsync(s.COD_SUCURSAL, s.COD_ZONIFICACION)).ToList(); return ApiResponse<IEnumerable<PosContenidoMesa>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ContenidoAsync)); return ApiResponse<IEnumerable<PosContenidoMesa>>.Fail(ex.Message); }
    }

    /// <summary>La foto del producto (archivo con su codigo en la carpeta configurada). Null si no hay.</summary>
    public async Task<PosImagen?> ImagenAsync(string codProducto)
    {
        try { return await PosImagenes.BuscarAsync(await _repo.RutaImagenesAsync(), codProducto); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ImagenAsync)); return null; }
    }

    public async Task<ApiResponse<PosPlano?>> PlanoAsync(string codUsuario)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<PosPlano?>.Fail(err!);
            return ApiResponse<PosPlano?>.Ok(s.COD_ZONIFICACION is null ? null : await _repo.PlanoAsync(s.COD_SUCURSAL!, s.COD_ZONIFICACION));
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(PlanoAsync)); return ApiResponse<PosPlano?>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosCartaItem>>> CartaAsync(string codUsuario, short? numUnidadComercial)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosCartaItem>>.Fail(err!);
            if (numUnidadComercial is { } m) await _repo.ValidaMesaAsync(m, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            var d = (await _repo.CartaAsync(numUnidadComercial)).ToList(); return ApiResponse<IEnumerable<PosCartaItem>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CartaAsync)); return ApiResponse<IEnumerable<PosCartaItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosFamiliaVista>>> FamiliasVistaAsync(string codUsuario, short? numUnidadComercial)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosFamiliaVista>>.Fail(err!);
            if (numUnidadComercial is { } m) await _repo.ValidaMesaAsync(m, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            var d = (await _repo.FamiliasVistaAsync(numUnidadComercial)).ToList(); return ApiResponse<IEnumerable<PosFamiliaVista>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(FamiliasVistaAsync)); return ApiResponse<IEnumerable<PosFamiliaVista>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PosCuenta>> CuentaAsync(string codUsuario, short codUnidadComercial)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<PosCuenta>.Fail(err!);
            await _repo.ValidaMesaAsync(codUnidadComercial, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            return ApiResponse<PosCuenta>.Ok(await _repo.CuentaAsync(codUnidadComercial));
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CuentaAsync)); return ApiResponse<PosCuenta>.Fail(ex.Message); }
    }

    // 51003: menos de 1 persona o la mesa no tiene cuenta abierta.
    public async Task<ApiResponse<int>> PersonasAsync(short codUnidadComercial, short canPersonas, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<int>.Fail(err!);
            return ApiResponse<int>.Ok(await _repo.PersonasAsync(codUnidadComercial, canPersonas, codUsuario, codEstacion));
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51003) { return ApiResponse<int>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(PersonasAsync)); return ApiResponse<int>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<int>> EnviarPendientesAsync(short codUnidadComercial, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<int>.Fail(err!);
            return ApiResponse<int>.Ok(await _repo.EnviarPendientesAsync(codUnidadComercial, codUsuario, codEstacion));
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(EnviarPendientesAsync)); return ApiResponse<int>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PosComandaResultado>> ComandaAsync(PosComandaDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<PosComandaResultado>.Fail(err!);
            await _repo.ValidaMesaAsync(dto.COD_UNIDAD_COMERCIAL, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            return ApiResponse<PosComandaResultado>.Ok(await _repo.ComandaAsync(dto, codUsuario, codEstacion));
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ComandaAsync)); return ApiResponse<PosComandaResultado>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosComboItem>>> CombosAsync(string codUsuario, short? numUnidadComercial)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosComboItem>>.Fail(err!);
            if (numUnidadComercial is { } m) await _repo.ValidaMesaAsync(m, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            var d = (await _repo.CombosAsync(numUnidadComercial)).ToList(); return ApiResponse<IEnumerable<PosComboItem>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CombosAsync)); return ApiResponse<IEnumerable<PosComboItem>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosComboCambioOpcion>>> ComboCambiosAsync(string codUsuario, short? numUnidadComercial)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosComboCambioOpcion>>.Fail(err!);
            if (numUnidadComercial is { } m) await _repo.ValidaMesaAsync(m, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            var d = (await _repo.ComboCambiosAsync(numUnidadComercial)).ToList(); return ApiResponse<IEnumerable<PosComboCambioOpcion>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ComboCambiosAsync)); return ApiResponse<IEnumerable<PosComboCambioOpcion>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<bool>> LineaCambiarAsync(PosLineaCambiarDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<bool>.Fail(err!);
            await _repo.LineaCambiarAsync(dto, codUsuario, codEstacion); return ApiResponse<bool>.Ok(true);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(LineaCambiarAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PosEscaneo?>> EscanearAsync(string codUsuario, string codigo, short? numUnidadComercial)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<PosEscaneo?>.Fail(err!);
            if (numUnidadComercial is { } m) await _repo.ValidaMesaAsync(m, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            return ApiResponse<PosEscaneo?>.Ok(await _repo.EscanearAsync(codigo, numUnidadComercial));
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(EscanearAsync)); return ApiResponse<PosEscaneo?>.Fail(ex.Message); }
    }

    // 50893 a 50897: validaciones del descuento (cuenta o linea invalida, valor, motivo, autorizador, tope): se devuelven como mensaje.
    // 50900 a 50904: validaciones de modificadores (opcion no valida, falta un grupo obligatorio, maximo, linea no valida, configuracion).
    private static bool EsValidacionModificador(Microsoft.Data.SqlClient.SqlException ex) => ex.Number is >= 50900 and <= 50904;

    public async Task<ApiResponse<IEnumerable<PosModificadorOpcion>>> ModificadoresAsync(short? numUnidadComercial, string codUsuario)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosModificadorOpcion>>.Fail(err!);
            var d = (await _repo.ModificadoresAsync(numUnidadComercial)).ToList(); return ApiResponse<IEnumerable<PosModificadorOpcion>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ModificadoresAsync)); return ApiResponse<IEnumerable<PosModificadorOpcion>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosObservacionRapida>>> ObservacionesRapidasAsync(string codUsuario)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosObservacionRapida>>.Fail(err!);
            var d = (await _repo.ObservacionesRapidasAsync()).ToList(); return ApiResponse<IEnumerable<PosObservacionRapida>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ObservacionesRapidasAsync)); return ApiResponse<IEnumerable<PosObservacionRapida>>.Fail(ex.Message); }
    }

    /// <summary>Cambia las opciones / adicionales de una linea ya registrada (no servida ni anulada).</summary>
    public async Task<ApiResponse<bool>> AplicarModificadoresAsync(PosLineaModificadoresDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<bool>.Fail(err!);
            await _repo.AplicarModificadoresAsync(dto, codUsuario, codEstacion); return ApiResponse<bool>.Ok(true);
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (EsValidacionModificador(ex)) { return ApiResponse<bool>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(AplicarModificadoresAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public Task<ApiResponse<PosModConfig>> ModConfigAsync() => Run(() => _repo.ModConfigAsync(), nameof(ModConfigAsync));

    public Task<ApiResponse<PosCargosEstadosConfig>> CargosEstadosConfigAsync() => Run(() => _repo.CargosEstadosConfigAsync(), nameof(CargosEstadosConfigAsync));

    // 50989: cargo, proceso o estado no valido.
    public async Task<ApiResponse<int>> CargosEstadosGuardarAsync(List<PosCargoEstadoAsignacion> asignaciones, string codUsuario, string codEstacion)
    {
        try { return ApiResponse<int>.Ok(await _repo.CargosEstadosGuardarAsync(asignaciones ?? new(), codUsuario, codEstacion)); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 50989) { return ApiResponse<int>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CargosEstadosGuardarAsync)); return ApiResponse<int>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PosModConfigGuardado>> ModConfigGuardarAsync(PosModConfig cfg)
    {
        try { return ApiResponse<PosModConfigGuardado>.Ok(await _repo.ModConfigGuardarAsync(cfg)); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (EsValidacionModificador(ex)) { return ApiResponse<PosModConfigGuardado>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ModConfigGuardarAsync)); return ApiResponse<PosModConfigGuardado>.Fail(ex.Message); }
    }

    private static bool EsValidacionDescuento(Microsoft.Data.SqlClient.SqlException ex) => ex.Number is >= 50893 and <= 50897;

    /// <summary>Aplica o quita un descuento manual. Si pasa del limite sin autorizacion, devuelve ESTADO = AUTORIZACION; con el usuario y la clave de un supervisor (se verifica la clave) se aplica.</summary>
    public async Task<ApiResponse<PosDescuentoResultado>> DescuentoAsync(PosDescuentoDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<PosDescuentoResultado>.Fail(err!);
            string? autoriza = null;
            if (!string.IsNullOrWhiteSpace(dto.AUTORIZA_USUARIO))
            {
                var hash = await _repo.HashUsuarioAsync(dto.AUTORIZA_USUARIO.Trim());
                if (string.IsNullOrEmpty(dto.AUTORIZA_CLAVE) || !PasswordHasher.Verify(dto.AUTORIZA_CLAVE, hash))
                    return ApiResponse<PosDescuentoResultado>.Fail("El usuario o la clave del supervisor no son validos.");
                autoriza = dto.AUTORIZA_USUARIO.Trim();
            }
            return ApiResponse<PosDescuentoResultado>.Ok(await _repo.DescuentoAsync(dto, autoriza, codUsuario, codEstacion));
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (EsValidacionDescuento(ex)) { return ApiResponse<PosDescuentoResultado>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DescuentoAsync)); return ApiResponse<PosDescuentoResultado>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosTipoUnidadIcono>>> TiposUnidadIconosAsync(string codUsuario)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosTipoUnidadIcono>>.Fail(err!);
            var d = (await _repo.TiposUnidadIconosAsync()).ToList(); return ApiResponse<IEnumerable<PosTipoUnidadIcono>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(TiposUnidadIconosAsync)); return ApiResponse<IEnumerable<PosTipoUnidadIcono>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosFormaPago>>> FormasPagoAsync(string codUsuario)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosFormaPago>>.Fail(err!);
            var d = (await _repo.FormasPagoAsync()).ToList(); return ApiResponse<IEnumerable<PosFormaPago>>.Ok(d, total: d.Count);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(FormasPagoAsync)); return ApiResponse<IEnumerable<PosFormaPago>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<IEnumerable<PosCliente>>> BuscarClientesAsync(string codUsuario, string buscar)
    {
        var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<IEnumerable<PosCliente>>.Fail(err!);
        return await Run(() => _repo.BuscarClientesAsync(buscar ?? ""), nameof(BuscarClientesAsync));
    }

    public async Task<ApiResponse<PosCliente>> GuardarClienteAsync(PosClienteGuardarDto dto, string codUsuario, string codEstacion)
    {
        var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<PosCliente>.Fail(err!);
        return await Run(() => _repo.GuardarClienteAsync(dto, codUsuario, codEstacion), nameof(GuardarClienteAsync));
    }

    /// <summary>Cobra la cuenta de la mesa con uno o varios medios de pago; la caja es la de la programacion del cajero.</summary>
    public async Task<ApiResponse<PosCobroResultado>> CobrarAsync(PosCobrarDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<PosCobroResultado>.Fail(err!);
            await _repo.ValidaMesaAsync(dto.COD_UNIDAD_COMERCIAL, s.COD_SUCURSAL, s.COD_ZONIFICACION);
            return ApiResponse<PosCobroResultado>.Ok(await _repo.CobrarAsync(dto, s.COD_CAJA, codUsuario, codEstacion));
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CobrarAsync)); return ApiResponse<PosCobroResultado>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<bool>> ReabrirCobroAsync(PosCobroReabrirDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await GuardiaVenta(codUsuario); if (s is null) return ApiResponse<bool>.Fail(err!);
            await _repo.ReabrirCobroAsync(dto, codUsuario, codEstacion); return ApiResponse<bool>.Ok(true);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ReabrirCobroAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<bool>> AnularLineaAsync(PosLineaAnularDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var (s, err) = await Guardia(codUsuario); if (s is null) return ApiResponse<bool>.Fail(err!);
            await _repo.AnularLineaAsync(dto, codUsuario, codEstacion); return ApiResponse<bool>.Ok(true);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(AnularLineaAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    /// <summary>Procesos de las zonas del local: cada uno es una sub pestana de Preparacion.</summary>
    public Task<ApiResponse<IEnumerable<PosPreparacionProceso>>> PreparacionProcesosAsync(string codUsuario) => Run(() => _repo.PreparacionProcesosAsync(codUsuario), nameof(PreparacionProcesosAsync));
    public Task<ApiResponse<IEnumerable<PosPreparacionLinea>>> PreparacionAsync(string codUsuario, string codProceso) => Run(() => _repo.PreparacionAsync(codUsuario, codProceso), nameof(PreparacionAsync));
    /// <summary>Estados de linea que ve el usuario en el tablero (por sus cargos).</summary>
    public Task<ApiResponse<IEnumerable<PosFormaCuenta>>> FormasCuentasAsync() => Run(() => _repo.FormasCuentasAsync(), nameof(FormasCuentasAsync));
    public Task<ApiResponse<IEnumerable<PosFormaCuentaCuenta>>> FormasCuentasCuentasAsync() => Run(() => _repo.FormasCuentasCuentasAsync(), nameof(FormasCuentasCuentasAsync));

    // 50995: sucursal, forma de pago o cuenta que no existe, fila incompleta o repetida.
    public Task<ApiResponse<IEnumerable<PosDeliveryTarifa>>> DeliveryTarifasAsync(string? codSucursal) => Run(() => _repo.DeliveryTarifasAsync(codSucursal), nameof(DeliveryTarifasAsync));

    // 50999: tramos invalidos, pedido que no es delivery, sin cuenta, sin producto de delivery o distancia sin tarifa.
    public async Task<ApiResponse<int>> DeliveryTarifasGuardarAsync(PosDeliveryTarifasDto dto, string codUsuario, string codEstacion)
    {
        try { return ApiResponse<int>.Ok(await _repo.DeliveryTarifasGuardarAsync(dto ?? new(), codUsuario, codEstacion)); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 50999) { return ApiResponse<int>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeliveryTarifasGuardarAsync)); return ApiResponse<int>.Fail(ex.Message); }
    }

    public Task<ApiResponse<PosDeliveryUbicacion?>> DeliveryUbicacionAsync(short codUnidadComercial) => Run(() => _repo.DeliveryUbicacionAsync(codUnidadComercial), nameof(DeliveryUbicacionAsync));

    public async Task<ApiResponse<PosDeliveryResultado>> DeliveryAplicarAsync(PosDeliveryAplicarDto dto, string codUsuario, string codEstacion)
    {
        try { return ApiResponse<PosDeliveryResultado>.Ok(await _repo.DeliveryAplicarAsync(dto, codUsuario, codEstacion)); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 50999) { return ApiResponse<PosDeliveryResultado>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DeliveryAplicarAsync)); return ApiResponse<PosDeliveryResultado>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<int>> FormasCuentasGuardarAsync(List<PosFormaCuenta> filas, string codUsuario, string codEstacion)
    {
        try { return ApiResponse<int>.Ok(await _repo.FormasCuentasGuardarAsync(filas ?? new(), codUsuario, codEstacion)); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 50995) { return ApiResponse<int>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(FormasCuentasGuardarAsync)); return ApiResponse<int>.Fail(ex.Message); }
    }

    public Task<ApiResponse<IEnumerable<PosMotivoAnulacion>>> MotivosAnulacionAsync() => Run(() => _repo.MotivosAnulacionAsync(), nameof(MotivosAnulacionAsync));
    public Task<ApiResponse<IEnumerable<PosEstadoVisible>>> EstadosVisiblesAsync(string codUsuario, string codProceso) => Run(() => _repo.EstadosVisiblesAsync(codUsuario, codProceso), nameof(EstadosVisiblesAsync));
    /// <summary>El producto de la propina de mozo de la configuracion general (vacio = el POS no ofrece propina).</summary>
    public Task<ApiResponse<PosPropinaConfig>> PropinaAsync() => Run(() => _repo.PropinaAsync(), nameof(PropinaAsync));
    /// <summary>Billetes y monedas de una moneda (COMERCIAL.BILLETAJE): montos rapidos del cobro en efectivo y conteo del cierre de caja.</summary>
    // 51002: rango de fechas invalido.
    public Task<ApiResponse<PosPropReglas>> PropinasReglasAsync(string? codSucursal = null) => Run(() => _repo.PropinasReglasAsync(codSucursal), nameof(PropinasReglasAsync));
    public Task<ApiResponse<bool>> PropinasReglasGuardarAsync(PosPropReglas r, string codUsuario, string codEstacion, string? codSucursal = null) => Run(async () => { await _repo.PropinasReglasGuardarAsync(r ?? new(), codUsuario, codEstacion, codSucursal); return true; }, nameof(PropinasReglasGuardarAsync));
    public Task<ApiResponse<bool>> PropinasReglasQuitarAsync(string codSucursal) => Run(async () => { await _repo.PropinasReglasQuitarAsync(codSucursal); return true; }, nameof(PropinasReglasQuitarAsync));
    public Task<ApiResponse<PosPropPeriodo>> PropinasPeriodoSugeridoAsync(string codUsuario, DateTime? hoy = null) => Run(() => _repo.PropinasPeriodoSugeridoAsync(codUsuario, hoy), nameof(PropinasPeriodoSugeridoAsync));
    public Task<ApiResponse<PosPropVistaPrevia>> PropinasVistaPreviaAsync(string codUsuario, DateTime? desde, DateTime? hasta, string? turno) => Run(() => _repo.PropinasVistaPreviaAsync(codUsuario, desde, hasta, turno), nameof(PropinasVistaPreviaAsync));
    public Task<ApiResponse<int>> PropinasLiquidarAsync(string codUsuario, PosPropLiquidarDto dto, string codEstacion) => Run(() => _repo.PropinasLiquidarAsync(codUsuario, dto ?? new(), codEstacion), nameof(PropinasLiquidarAsync));
    public Task<ApiResponse<PosPropHistorial>> PropinasHistorialAsync(DateTime? desde, DateTime? hasta, int? numLiquidacion) => Run(() => _repo.PropinasHistorialAsync(desde, hasta, numLiquidacion), nameof(PropinasHistorialAsync));

    public async Task<ApiResponse<PosCajaTurnosResultado>> CajaTurnosAsync(PosCajaTurnosFiltro f)
    {
        try { return ApiResponse<PosCajaTurnosResultado>.Ok(await _repo.CajaTurnosAsync(f ?? new())); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51002) { return ApiResponse<PosCajaTurnosResultado>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CajaTurnosAsync)); return ApiResponse<PosCajaTurnosResultado>.Fail(ex.Message); }
    }
    public async Task<ApiResponse<PosCajaTurnoDetalle>> CajaTurnoDetalleAsync(string codCaja, DateTime fecCierre, string codTurno)
    {
        try { return ApiResponse<PosCajaTurnoDetalle>.Ok(await _repo.CajaTurnoDetalleAsync(codCaja, fecCierre, codTurno)); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51070) { return ApiResponse<PosCajaTurnoDetalle>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(CajaTurnoDetalleAsync)); return ApiResponse<PosCajaTurnoDetalle>.Fail(ex.Message); }
    }

    public Task<ApiResponse<List<PosGastoCategoria>>> GastosCategoriasAsync(string codUsuario) => Run(() => _repo.GastosCategoriasAsync(codUsuario), nameof(GastosCategoriasAsync));
    public Task<ApiResponse<bool>> GastosCategoriasGuardarAsync(List<PosGastoCategoria> categorias, string codUsuario, string codEstacion) => Run(async () => { await _repo.GastosCategoriasGuardarAsync(categorias ?? new(), codUsuario, codEstacion); return true; }, nameof(GastosCategoriasGuardarAsync));
    public Task<ApiResponse<int>> GastoRegistrarAsync(string codUsuario, PosGastoDto dto, string codEstacion) => Run(() => _repo.GastoRegistrarAsync(codUsuario, dto ?? new(), codEstacion), nameof(GastoRegistrarAsync));
    public Task<ApiResponse<int>> GastoImagenAgregarAsync(int numGasto, string nombre, string tipoContenido, byte[] archivo, string codUsuario, string codEstacion) => Run(() => _repo.GastoImagenAgregarAsync(numGasto, nombre, tipoContenido, archivo, codUsuario, codEstacion), nameof(GastoImagenAgregarAsync));
    public Task<(string Nombre, string Tipo, byte[] Archivo)?> GastoImagenAsync(int numImagen) => _repo.GastoImagenAsync(numImagen);
    public Task<ApiResponse<List<PosGastoOperacion>>> GastosOperacionesAsync(DateTime? fecha) => Run(() => _repo.GastosOperacionesAsync(fecha), nameof(GastosOperacionesAsync));
    public Task<ApiResponse<List<PosGastoTope>>> GastosTopesAsync() => Run(() => _repo.GastosTopesAsync(), nameof(GastosTopesAsync));
    public Task<ApiResponse<bool>> GastosTopesGuardarAsync(List<PosGastoTope> topes, string codUsuario, string codEstacion) => Run(async () => { await _repo.GastosTopesGuardarAsync(topes ?? new(), codUsuario, codEstacion); return true; }, nameof(GastosTopesGuardarAsync));
    public Task<ApiResponse<List<PosRendicionPendiente>>> RendicionPendientesAsync(string codUsuario, string? caja, DateTime? desde, DateTime? hasta, bool porPermisos = false) => Run(() => _repo.RendicionPendientesAsync(codUsuario, caja, desde, hasta, porPermisos), nameof(RendicionPendientesAsync));
    public Task<ApiResponse<int>> RendicionAprobarAsync(string codUsuario, PosRendicionAprobarDto dto, string codEstacion, bool porPermisos = false) => Run(() => _repo.RendicionAprobarAsync(codUsuario, dto ?? new(), codEstacion, porPermisos), nameof(RendicionAprobarAsync));
    public Task<ApiResponse<PosRendicionesListado>> RendicionesAsync(string codUsuario, DateTime? desde, DateTime? hasta, bool porPermisos = false) => Run(() => _repo.RendicionesAsync(codUsuario, desde, hasta, porPermisos), nameof(RendicionesAsync));
    public Task<ApiResponse<bool>> RendicionGastoAprobarAsync(int numRendicion, int numGasto, bool aprobar, string codUsuario, string codEstacion, bool porPermisos = false) => Run(async () => { await _repo.RendicionGastoAprobarAsync(numRendicion, numGasto, aprobar, codUsuario, codEstacion, porPermisos); return true; }, nameof(RendicionGastoAprobarAsync));
    public Task<ApiResponse<bool>> RendicionAnularAsync(int numRendicion, PosRendicionAnularDto dto, string codUsuario, string codEstacion, bool porPermisos = false) => Run(async () => { await _repo.RendicionAnularAsync(numRendicion, dto?.DES_MOTIVO ?? "", codUsuario, codEstacion, porPermisos); return true; }, nameof(RendicionAnularAsync));
    public Task<ApiResponse<PosGastosListado>> GastosListarAsync(string codUsuario, DateTime? desde, DateTime? hasta, bool soloPendientes) => Run(() => _repo.GastosListarAsync(codUsuario, desde, hasta, soloPendientes), nameof(GastosListarAsync));

    /// <summary>Solo un administrador anula: si quien opera no lo es, otro administrador pone su usuario y su clave (se verifica la clave).</summary>
    public async Task<ApiResponse<bool>> GastoAnularAsync(int numGasto, PosGastoAnularDto dto, string codUsuario, string codEstacion)
    {
        try
        {
            var admin = codUsuario;
            if (!string.IsNullOrWhiteSpace(dto?.AUTORIZA_USUARIO))
            {
                var hash = await _repo.HashUsuarioAsync(dto.AUTORIZA_USUARIO.Trim());
                if (string.IsNullOrEmpty(dto.AUTORIZA_CLAVE) || !PasswordHasher.Verify(dto.AUTORIZA_CLAVE, hash)) return ApiResponse<bool>.Fail("El usuario o la clave del administrador no son validos.");
                admin = dto.AUTORIZA_USUARIO.Trim();
            }
            await _repo.GastoAnularAsync(numGasto, dto?.DES_MOTIVO ?? "", admin, codEstacion); return ApiResponse<bool>.Ok(true);
        }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GastoAnularAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PosVpResultado>> VentasPropinasAsync(PosVpFiltro f)
    {
        try { return ApiResponse<PosVpResultado>.Ok(await _repo.VentasPropinasAsync(f ?? new())); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51002) { return ApiResponse<PosVpResultado>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(VentasPropinasAsync)); return ApiResponse<PosVpResultado>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PosVentasPorProducto>> ProductosVendidosAsync(PosProductosFiltro f)
    {
        try { return ApiResponse<PosVentasPorProducto>.Ok(await _repo.ProductosVendidosAsync(f ?? new())); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51002) { return ApiResponse<PosVentasPorProducto>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ProductosVendidosAsync)); return ApiResponse<PosVentasPorProducto>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<PosDashboard>> DashboardAsync(string? codSucursal, DateTime? desde, DateTime? hasta, string? codTurno, string? codMoneda)
    {
        try { return ApiResponse<PosDashboard>.Ok(await _repo.DashboardAsync(codSucursal, desde, hasta, codTurno, codMoneda)); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51002) { return ApiResponse<PosDashboard>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(DashboardAsync)); return ApiResponse<PosDashboard>.Fail(ex.Message); }
    }

    public Task<ApiResponse<IEnumerable<PosBilletajeMant>>> BilletajeTodosAsync(string? codMoneda) => Run(() => _repo.BilletajeTodosAsync(codMoneda), nameof(BilletajeTodosAsync));
    public Task<ApiResponse<byte[]?>> BilletajeImagenAsync(string codMoneda, decimal valDenominacion) => Run(() => _repo.BilletajeImagenAsync(codMoneda.Trim().ToUpperInvariant(), valDenominacion), nameof(BilletajeImagenAsync));

    // 51001: moneda inexistente, valor o tipo invalido, denominacion inexistente.
    public async Task<ApiResponse<bool>> BilletajeGuardarAsync(PosBilletajeGuardarDto dto, string codUsuario, string codEstacion)
    {
        try { await _repo.BilletajeGuardarAsync(dto, codUsuario, codEstacion); return ApiResponse<bool>.Ok(true); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51001) { return ApiResponse<bool>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(BilletajeGuardarAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<bool>> BilletajeEliminarAsync(string codMoneda, decimal valDenominacion)
    {
        try { await _repo.BilletajeEliminarAsync(codMoneda, valDenominacion); return ApiResponse<bool>.Ok(true); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 51001) { return ApiResponse<bool>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(BilletajeEliminarAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public Task<ApiResponse<IEnumerable<PosBilletaje>>> BilletajeAsync(string codMoneda) => Run(() => _repo.BilletajeAsync(string.IsNullOrWhiteSpace(codMoneda) ? "PEN" : codMoneda.Trim().ToUpperInvariant()), nameof(BilletajeAsync));
    /// <summary>Los mozos programados en la sucursal y el turno del cajero.</summary>
    public Task<ApiResponse<IEnumerable<PosMozo>>> MozosAsync(string codUsuario) => Run(() => _repo.MozosAsync(codUsuario), nameof(MozosAsync));
    public Task<ApiResponse<IEnumerable<PosTipoContacto>>> TiposContactoAsync() => Run(() => _repo.TiposContactoAsync(), nameof(TiposContactoAsync));
    public Task<ApiResponse<IEnumerable<PosContacto>>> ClienteContactosAsync(decimal codEntidad) => Run(() => _repo.ClienteContactosAsync(codEntidad), nameof(ClienteContactosAsync));
    public Task<ApiResponse<bool>> ClienteContactosGuardarAsync(decimal codEntidad, PosContactosGuardarDto dto, string codUsuario, string codEstacion)
        => Run(async () => { await _repo.ClienteContactosGuardarAsync(codEntidad, dto, codUsuario, codEstacion); return true; }, nameof(ClienteContactosGuardarAsync));
    public Task<ApiResponse<IEnumerable<PosFamiliaSinProceso>>> FamiliasSinProcesoAsync(string codUsuario) => Run(() => _repo.FamiliasSinProcesoAsync(codUsuario), nameof(FamiliasSinProcesoAsync));
    public Task<ApiResponse<IEnumerable<PosFacturacionFila>>> FacturacionAsync(string codUsuario) => Run(() => _repo.FacturacionAsync(codUsuario), nameof(FacturacionAsync));

    public async Task<ApiResponse<IEnumerable<PosFamilia>>> FamiliasCartaAsync()
    {
        try { var d = (await _repo.FamiliasCartaAsync()).ToList(); return ApiResponse<IEnumerable<PosFamilia>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(FamiliasCartaAsync)); return ApiResponse<IEnumerable<PosFamilia>>.Fail(ex.Message); }
    }

    public Task<ApiResponse<bool>> PreparacionConfigGuardarAsync(PosPreparacionConfigDto dto, string codUsuario, string codEstacion)
        => Run(async () => { await _repo.PreparacionConfigGuardarAsync(dto, codUsuario, codEstacion); return true; }, nameof(PreparacionConfigGuardarAsync));

    /// <summary>Divide (algunas lineas o parte de su cantidad) o une (todas las lineas) la cuenta de una mesa con la de otra.</summary>
    public Task<ApiResponse<PosCuentaMoverResultado>> CuentaMoverAsync(PosCuentaMoverDto dto, string codUsuario, string codEstacion)
        => Run(() => _repo.CuentaMoverAsync(dto, codUsuario, codEstacion), nameof(CuentaMoverAsync));

    // 50994: la observacion esta vacia o la linea ya no la admite.
    public async Task<ApiResponse<bool>> LineaObservacionAsync(PosLineaObservacionDto dto, string codUsuario, string codEstacion)
    {
        try { await _repo.LineaObservacionAsync(dto, codUsuario, codEstacion); return ApiResponse<bool>.Ok(true); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 50994) { return ApiResponse<bool>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(LineaObservacionAsync)); return ApiResponse<bool>.Fail(ex.Message); }
    }

    public Task<ApiResponse<bool>> LineaEstadoAsync(PosLineaEstadoDto dto, string codUsuario, string codEstacion)
        => Run(async () => { await _repo.LineaEstadoAsync(dto, codUsuario, codEstacion); return true; }, nameof(LineaEstadoAsync));

}
