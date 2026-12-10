using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.API.Controllers;

/// <summary>REGISTRO DE MOVIMIENTOS DE CAJA (clase CAJAS) y REGISTRO DE TRANSACCIONES BANCARIAS (clase BANCO) sobre FINANZAS.OPERACIONES_CAJA_BANCOS: una sola API, la clase va en la ruta.
/// Las dos opciones de menu comparten el objeto, asi que comparten el permiso por verbo: GET consulta; POST crea; PUT modifica, anula y opera la caja (apertura, cierre, liquidacion); DELETE no se usa (una operacion se anula, no se borra).
/// Las reglas (caja aperturada, comprobantes por pagar, saldos, transferencia con contrapartida) estan en los SP del script 216.</summary>
[Authorize]
[Route("api/v1/finanzas/caja-bancos")]
[ExigePermiso("FINANZAS.OPERACIONES_CAJA_BANCOS")]
public class CajaBancosController : BaseController
{
    private const string Clases = "{clase:regex(^(CAJAS|BANCO)$)}";
    private readonly ICajaBancosService _service;
    private readonly IPosService _pos;
    public CajaBancosController(ICajaBancosService service, IPosService pos) { _service = service; _pos = pos; }

    /// <summary>Registro de Movimientos de Caja (clase CAJAS): solo se entra POR PROGRAMACION, como en el POS: la caja es la del cajero programado en este turno; si no estas programado no hay acceso. En BANCO no aplica (devuelve null).</summary>
    private async Task<(string? Caja, IActionResult? Error)> CajaProgramadaAsync(string clase)
    {
        if (!string.Equals(clase, "CAJAS", StringComparison.OrdinalIgnoreCase)) return (null, null);
        var s = await _pos.SesionAsync(GetCodUsuario());
        if (!s.Success || s.Data is null || !s.Data.FLG_PERMITIDO || string.IsNullOrWhiteSpace(s.Data.COD_CAJA))
            return (null, StatusCode(403, ApiResponse<object>.Fail(!string.IsNullOrWhiteSpace(s.Data?.DES_MOTIVO) ? s.Data!.DES_MOTIVO! : "Solo puedes usar las cajas en las que estas programado: no tienes una caja programada en este turno.")));
        return (s.Data.COD_CAJA.Trim(), null);
    }
    private static bool EsDeLaCaja(string? cajaOp, string? caja) => string.Equals((cajaOp ?? "").Trim(), (caja ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
    private IActionResult OtraCaja() => StatusCode(403, ApiResponse<object>.Fail("Esa caja no es la que tienes programada en este turno."));
    private async Task<bool> OperacionEsDeLaCajaAsync(string clase, decimal numOperacion, string caja) { var r = await _service.GetByIdAsync(clase.ToUpperInvariant(), numOperacion); return r.Success && r.Data is not null && EsDeLaCaja(r.Data.Cabecera.COD_CAJA, caja); }

    [HttpGet(Clases)]
    public async Task<IActionResult> Search(string clase, [FromQuery] CajaBancoSearchDto dto)
    { var (caja, err) = await CajaProgramadaAsync(clase); if (err is not null) return err;
      var r = await _service.SearchAsync(clase.ToUpperInvariant(), dto);
      if (r.Success && caja is not null && r.Data is not null) { var d = r.Data.Where(o => EsDeLaCaja(o.COD_CAJA, caja)).ToList(); r = ApiResponse<IEnumerable<CajaBancoOperacion>>.Ok(d, total: d.Count); }
      return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet(Clases + "/loadcombos")]
    public async Task<IActionResult> Loadcombos(string clase)
    { var (caja, err) = await CajaProgramadaAsync(clase); if (err is not null) return err;
      var r = await _service.LoadcombosAsync(clase.ToUpperInvariant());
      if (r.Success && caja is not null && r.Data is not null) r.Data.CAJAS = r.Data.CAJAS.Where(c => EsDeLaCaja(c.COD_CAJA, caja)).ToList();
      return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet(Clases + "/{NUM_OPERACION:decimal}")]
    public async Task<IActionResult> GetById(string clase, decimal NUM_OPERACION)
    { var (caja, err) = await CajaProgramadaAsync(clase); if (err is not null) return err;
      var r = await _service.GetByIdAsync(clase.ToUpperInvariant(), NUM_OPERACION);
      if (r.Success && caja is not null && r.Data is not null && !EsDeLaCaja(r.Data.Cabecera.COD_CAJA, caja)) return OtraCaja();
      return r.Success ? Ok(r) : NotFound(r); }

    /// <summary>Crea la operacion (NUM_OPERACION se ignora). Devuelve su numero y, en una transferencia, el de la contrapartida.</summary>
    [HttpPost(Clases)]
    public async Task<IActionResult> Insert(string clase, [FromBody] CajaBancoGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var (caja, err) = await CajaProgramadaAsync(clase); if (err is not null) return err;
      if (caja is not null) dto.COD_CAJA = caja;
      dto.NUM_OPERACION = 0;
      var r = await _service.GuardarAsync(clase.ToUpperInvariant(), dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Modifica una operacion en estado REG (el numero va en la ruta).</summary>
    [HttpPut(Clases + "/{NUM_OPERACION:decimal}")]
    public async Task<IActionResult> Update(string clase, decimal NUM_OPERACION, [FromBody] CajaBancoGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var (caja, err) = await CajaProgramadaAsync(clase); if (err is not null) return err;
      if (caja is not null) { if (!await OperacionEsDeLaCajaAsync(clase, NUM_OPERACION, caja)) return OtraCaja(); dto.COD_CAJA = caja; }
      dto.NUM_OPERACION = NUM_OPERACION;
      var r = await _service.GuardarAsync(clase.ToUpperInvariant(), dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut(Clases + "/{NUM_OPERACION:decimal}/anular")]
    public async Task<IActionResult> Anular(string clase, decimal NUM_OPERACION, [FromBody] CajaBancoAnularDto dto)
    { var (caja, err) = await CajaProgramadaAsync(clase); if (err is not null) return err;
      if (caja is not null && !await OperacionEsDeLaCajaAsync(clase, NUM_OPERACION, caja)) return OtraCaja();
      var r = await _service.AnularAsync(clase.ToUpperInvariant(), NUM_OPERACION, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Comprobantes de compras por pagar de la entidad (conciliacion APR o CNT), con lo que falta pagar de cada uno. NUM_OPERACION: al editar, la propia operacion no cuenta.</summary>
    [HttpGet("por-pagar")]
    public async Task<IActionResult> PorPagar([FromQuery] decimal COD_ENTIDAD, [FromQuery] string? COD_MONEDA, [FromQuery] decimal NUM_OPERACION = 0, [FromQuery] bool COBRO = false)
    { var r = await _service.PorPagarAsync(COD_ENTIDAD, COD_MONEDA, NUM_OPERACION, COBRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("entidades")]
    public async Task<IActionResult> Entidades([FromQuery] string search, [FromQuery] bool persona = false)
    { var r = await _service.BuscarEntidadesAsync(search, persona); return r.Success ? Ok(r) : BadRequest(r); }

    // caja: aperturas, apertura, cierre y liquidacion (solo la clase CAJAS)
    [HttpGet("cajas/{COD_CAJA}/saldos")]
    public async Task<IActionResult> CajaSaldos(string COD_CAJA) { var (caja, err) = await CajaProgramadaAsync("CAJAS"); if (err is not null) return err; if (!EsDeLaCaja(COD_CAJA, caja)) return OtraCaja(); var r = await _service.CajaSaldosAsync(COD_CAJA); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("cajas/{COD_CAJA}/apertura")]
    public async Task<IActionResult> CajaApertura(string COD_CAJA, [FromBody] CajaBancoAperturaDto dto)
    { var (caja, err) = await CajaProgramadaAsync("CAJAS"); if (err is not null) return err; if (!EsDeLaCaja(COD_CAJA, caja)) return OtraCaja(); var r = await _service.CajaAperturaAsync(COD_CAJA, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("cajas/{COD_CAJA}/cierre")]
    public async Task<IActionResult> CajaCierre(string COD_CAJA)
    { var (caja, err) = await CajaProgramadaAsync("CAJAS"); if (err is not null) return err; if (!EsDeLaCaja(COD_CAJA, caja)) return OtraCaja(); var r = await _service.CajaCierreAsync(COD_CAJA, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("cajas/{COD_CAJA}/liquidacion")]
    public async Task<IActionResult> CajaLiquidacion(string COD_CAJA, [FromBody] CajaBancoLiquidacionDto dto)
    { var (caja, err) = await CajaProgramadaAsync("CAJAS"); if (err is not null) return err; if (!EsDeLaCaja(COD_CAJA, caja)) return OtraCaja(); var r = await _service.CajaLiquidacionAsync(COD_CAJA, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
