using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.API.Controllers;

[Authorize]
[Route("api/v1/comercial/unidades-comerciales")]
[ExigePermiso("COMERCIAL.UNIDADES_COMERCIALES")]
public class ComercialUnidadesComercialesController : BaseController
{
    private readonly IComercialUnidadesComercialesService _service;
    public ComercialUnidadesComercialesController(IComercialUnidadesComercialesService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    { var r = await _service.GetAllAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_UNIDAD_COMERCIAL:int}")]
    public async Task<IActionResult> GetById(short NUM_UNIDAD_COMERCIAL)
    { var r = await _service.GetByIdAsync(NUM_UNIDAD_COMERCIAL); return r.Success ? Ok(r) : NotFound(r); }

    [HttpGet("combobox")]
    public async Task<IActionResult> GetCombobox()
    { var r = await _service.GetComboboxAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] ComercialUnidadesComercialesSearchDto dto)
    { var r = await _service.SearchAsync(dto); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Unidades de una zonificación con su posición y tamaño en el plano (cm): para el plano de ubicación y el POS de restaurante.</summary>
    [HttpGet("por-zona/{COD_SUCURSAL}/{COD_ZONIFICACION}")]
    public async Task<IActionResult> PorZona(string COD_SUCURSAL, string COD_ZONIFICACION)
    { var r = await _service.PorZonaAsync(COD_SUCURSAL, COD_ZONIFICACION); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Zonificación cuyo plano se usa para la zona dada (ella misma o su zona padre más cercana con plano).</summary>
    [HttpGet("zona-plano/{COD_SUCURSAL}/{COD_ZONIFICACION}")]
    public async Task<IActionResult> ZonaPlano(string COD_SUCURSAL, string COD_ZONIFICACION)
    { var r = await _service.ZonaPlanoAsync(COD_SUCURSAL, COD_ZONIFICACION); return r.Success ? Ok(r) : NotFound(r); }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] ComercialUnidadesComercialesInsertDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.InsertAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] ComercialUnidadesComercialesUpdateDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.UpdateAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Fija (o quita, con todo vacío) la posición y el tamaño de la unidad en el plano. Es una modificación: pide permiso de PUT.</summary>
    [HttpPut("ubicar")]
    public async Task<IActionResult> Ubicar([FromBody] ComercialUnidadesComercialesUbicarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.UbicarAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{NUM_UNIDAD_COMERCIAL:int}")]
    public async Task<IActionResult> Delete(short NUM_UNIDAD_COMERCIAL)
    { var r = await _service.DeleteAsync(NUM_UNIDAD_COMERCIAL); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Configuración del locker (filas, columnas, nomenclatura, alto) y cuántos casilleros tiene.</summary>
    [HttpGet("{NUM_UNIDAD_COMERCIAL:int}/locker")]
    public async Task<IActionResult> Locker(short NUM_UNIDAD_COMERCIAL)
    { var r = await _service.LockerAsync(NUM_UNIDAD_COMERCIAL); return r.Success ? Ok(r) : NotFound(r); }

    [HttpGet("{NUM_UNIDAD_COMERCIAL:int}/casilleros")]
    public async Task<IActionResult> Casilleros(short NUM_UNIDAD_COMERCIAL)
    { var r = await _service.CasillerosAsync(NUM_UNIDAD_COMERCIAL); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Genera todos los casilleros del locker (reemplaza los anteriores). Es una modificación: pide permiso de PUT.</summary>
    [HttpPut("casilleros/generar")]
    public async Task<IActionResult> GenerarCasilleros([FromBody] ComercialLockerGenerarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.GenerarCasillerosAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Edita la descripcion y el estado de una sub unidad (casillero) del locker. Es una modificación: pide permiso de PUT.</summary>
    [HttpPut("casilleros")]
    public async Task<IActionResult> ActualizarSubUnidad([FromBody] ComercialSubUnidadUpdateDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.ActualizarSubUnidadAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{NUM_UNIDAD_COMERCIAL:int}/casilleros")]
    public async Task<IActionResult> QuitarCasilleros(short NUM_UNIDAD_COMERCIAL)
    { var r = await _service.QuitarCasillerosAsync(NUM_UNIDAD_COMERCIAL, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
