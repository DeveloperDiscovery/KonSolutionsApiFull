using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.API.Controllers;

[Authorize]
[Route("api/v1/comercial/catalogos-precios")]
[ExigePermiso("COMERCIAL.CATALOGOS_PRECIOS")]
public class CatalogosPreciosController : BaseController
{
    private readonly ICatalogosPreciosService _service;
    public CatalogosPreciosController(ICatalogosPreciosService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    { var r = await _service.GetAllAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_CATALOGO_PRECIOS}")]
    public async Task<IActionResult> GetById(int NUM_CATALOGO_PRECIOS)
    { var r = await _service.GetByIdAsync(NUM_CATALOGO_PRECIOS); return r.Success ? Ok(r) : NotFound(r); }

    [HttpGet("combobox")]
    public async Task<IActionResult> GetCombobox()
    { var r = await _service.GetComboboxAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Temporadas de la entidad de la empresa (por defecto la de la configuracion general).</summary>
    [HttpGet("temporadas-combo")]
    public async Task<IActionResult> GetTemporadasCombo([FromQuery] decimal? codEntidad = null)
    { var r = await _service.GetTemporadasComboAsync(codEntidad); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Colecciones de una temporada de la entidad de la empresa.</summary>
    [HttpGet("colecciones-combo/{numTemporada:int}")]
    public async Task<IActionResult> GetColeccionesCombo(short numTemporada, [FromQuery] decimal? codEntidad = null)
    { var r = await _service.GetColeccionesComboAsync(numTemporada, codEntidad); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Grupos, familias y subfamilias (para los combos en cascada de la seleccion multiple).</summary>
    [HttpGet("clasificacion")]
    public async Task<IActionResult> GetClasificacion()
    { var r = await _service.GetClasificacionAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Productos que todavia no estan en el catalogo, filtrados por grupo / familia / subfamilia / tipo de producto / texto. FLG_COMBO = su familia es de combos.</summary>
    [HttpGet("{numCatalogoPrecios:int}/productos-filtro")]
    public async Task<IActionResult> GetProductosFiltro(int numCatalogoPrecios, [FromQuery] string? grupo = null, [FromQuery] string? familia = null, [FromQuery] string? subFamilia = null,
        [FromQuery] string? tipoProducto = null, [FromQuery] string? search = null)
    { var r = await _service.GetProductosFiltroAsync(numCatalogoPrecios, grupo, familia, subFamilia, tipoProducto, search); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Copia el catalogo (cabecera, precios y componentes de combo) en uno nuevo; el numero nuevo vuelve en Codigo.</summary>
    [HttpPost("{numCatalogoPrecios:int}/copiar")]
    public async Task<IActionResult> Copiar(int numCatalogoPrecios, [FromBody] CatalogoCopiarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.CopiarAsync(numCatalogoPrecios, dto, GetCodUsuario(), GetEstacion());
      return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Productos del catalogo que son COMBO (clasificacion de la configuracion general o reglas de combo del sub canal).</summary>
    [HttpGet("{numCatalogoPrecios:int}/productos-combo")]
    public async Task<IActionResult> GetProductosCombo(int numCatalogoPrecios)
    { var r = await _service.GetProductosComboAsync(numCatalogoPrecios); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Componentes de la composicion de un producto combo.</summary>
    [HttpGet("combo-componentes/{codProducto}")]
    public async Task<IActionResult> GetComboComponentes(string codProducto)
    { var r = await _service.GetComboComponentesAsync(codProducto); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>A que precio se vende un producto (por mesa, o por unidad de negocio/canal/sucursal/zona) en una fecha y hora: base + promociones + tope.</summary>
    [HttpGet("precio")]
    public async Task<IActionResult> ResolverPrecio([FromQuery] PrecioResolverDto dto)
    { if (string.IsNullOrWhiteSpace(dto.COD_PRODUCTO)) return BadRequest("Indica el producto.");
      var r = await _service.ResolverPrecioAsync(dto); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] CatalogosPreciosSearchDto dto)
    { var r = await _service.SearchAsync(dto); return r.Success ? Ok(r) : BadRequest(r); }

    // POST = crear, PUT = modificar. El SP _INSERT ya no hace upsert.
    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] CatalogosPreciosInsertDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.InsertAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] CatalogosPreciosUpdateDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.UpdateAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{NUM_CATALOGO_PRECIOS}")]
    public async Task<IActionResult> Delete(int NUM_CATALOGO_PRECIOS)
    { var r = await _service.DeleteAsync(NUM_CATALOGO_PRECIOS); return r.Success ? Ok(r) : BadRequest(r); }

}