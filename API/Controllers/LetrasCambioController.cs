using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.API.Controllers;

/// <summary>LETRAS DE CAMBIO por cobrar (clase LPCOB) y por pagar (LPPAG): una sola API, la clase va en la ruta. Las dos opciones de menu comparten el objeto FINANZAS.LETRAS_CAMBIO, asi que comparten el permiso por verbo:
/// GET consulta; POST gira una letra; PUT modifica una recien girada, anexa o quita facturas y registra movimientos (aceptar, cobranza, descuento, cobro o pago, endoso, garantia, protesto, renovacion, anulacion); DELETE no se usa (una letra se anula).
/// Las reglas (estados, plata en Caja y Bancos, renovacion, canje) estan en los SP del script 222.</summary>
[Authorize]
[Route("api/v1/finanzas/letras-cambio")]
[ExigePermiso("FINANZAS.LETRAS_CAMBIO")]
public class LetrasCambioController : BaseController
{
    // sin corchetes ni llaves: MVC toma [..] como token de ruta y {..} como parametro
    private const string Clases = "{clase:regex(^\\w+$)}";
    private readonly ILetrasCambioService _service;
    public LetrasCambioController(ILetrasCambioService service) => _service = service;

    [HttpGet(Clases)]
    public async Task<IActionResult> Search(string clase, [FromQuery] LetraSearchDto dto) { var r = await _service.SearchAsync(clase.ToUpperInvariant(), dto); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet(Clases + "/loadcombos")]
    public async Task<IActionResult> Loadcombos(string clase) { var r = await _service.LoadcombosAsync(clase.ToUpperInvariant()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet(Clases + "/{NUM_LETRA:decimal}")]
    public async Task<IActionResult> GetById(string clase, decimal NUM_LETRA) { var r = await _service.GetByIdAsync(clase.ToUpperInvariant(), NUM_LETRA); return r.Success ? Ok(r) : NotFound(r); }

    /// <summary>Comprobantes de la entidad (ventas para LPCOB, compras para LPPAG) que la letra puede cancelar; NUM_LETRA: al editar, la propia letra no cuenta.</summary>
    [HttpGet(Clases + "/documentos-disponibles")]
    public async Task<IActionResult> Documentos(string clase, [FromQuery] decimal COD_ENTIDAD, [FromQuery] string COD_MONEDA, [FromQuery] decimal NUM_LETRA = 0)
    { var r = await _service.DocumentosDisponiblesAsync(clase.ToUpperInvariant(), COD_ENTIDAD, COD_MONEDA, NUM_LETRA); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("buscar-entidades")]
    public async Task<IActionResult> Entidades([FromQuery] string search) { var r = await _service.BuscarEntidadesAsync(search); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Gira una letra (estado GIR). NUM_LETRA se ignora.</summary>
    [HttpPost(Clases)]
    public async Task<IActionResult> Insert(string clase, [FromBody] LetraGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState); dto.NUM_LETRA = 0; var r = await _service.GuardarAsync(clase.ToUpperInvariant(), dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Modifica una letra recien girada (el numero va en la ruta).</summary>
    [HttpPut(Clases + "/{NUM_LETRA:decimal}")]
    public async Task<IActionResult> Update(string clase, decimal NUM_LETRA, [FromBody] LetraGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState); dto.NUM_LETRA = NUM_LETRA; var r = await _service.GuardarAsync(clase.ToUpperInvariant(), dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Anexa facturas a la letra (o cambia lo canjeado de una ya anexada); sirve en letra girada o aceptada. Devuelve la ficha al dia.</summary>
    [HttpPut(Clases + "/{NUM_LETRA:decimal}/documentos")]
    public async Task<IActionResult> Anexar(string clase, decimal NUM_LETRA, [FromBody] LetraAnexarDto dto)
    { var r = await _service.AnexarAsync(clase.ToUpperInvariant(), NUM_LETRA, dto.DOCUMENTOS, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Quita una factura de la letra.</summary>
    [HttpPut(Clases + "/{NUM_LETRA:decimal}/documentos/{NUM_REGISTRO:decimal}/quitar")]
    public async Task<IActionResult> Quitar(string clase, decimal NUM_LETRA, decimal NUM_REGISTRO)
    { var r = await _service.QuitarAsync(clase.ToUpperInvariant(), NUM_LETRA, NUM_REGISTRO, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Registra un movimiento: la accion (ACE, COB, DSC...) la elige el boton del flujo y el estado de la letra decide si se puede.</summary>
    [HttpPut(Clases + "/{NUM_LETRA:decimal}/movimiento")]
    public async Task<IActionResult> Movimiento(string clase, decimal NUM_LETRA, [FromBody] LetraMovimientoDto dto)
    { var r = await _service.MovimientoAsync(clase.ToUpperInvariant(), NUM_LETRA, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
