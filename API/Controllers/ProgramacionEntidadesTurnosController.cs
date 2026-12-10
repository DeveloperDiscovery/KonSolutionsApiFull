using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Administracion;
using KonSolutionsApi.Infrastructure.Repositories;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Programación de turnos de los trabajadores (calendario por mes / semana / día).</summary>
[Authorize]
[Route("api/v1/administracion/programacion-turnos")]
[ExigePermiso("ADMINISTRACION.PROGRAMACION_ENTIDADES_TURNOS")]
public class ProgramacionEntidadesTurnosController : BaseController
{
    private readonly ProgramacionEntidadesTurnosRepository _repo;
    public ProgramacionEntidadesTurnosController(ProgramacionEntidadesTurnosRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> Rango([FromQuery] DateTime desde, [FromQuery] DateTime hasta, [FromQuery] string? sucursal = null, [FromQuery] string? zona = null,
        [FromQuery] string? turno = null, [FromQuery] decimal? entidad = null, [FromQuery] string? search = null)
    {
        try { var d = (await _repo.RangoAsync(desde, hasta, sucursal, zona, turno, entidad, search)).ToList(); return Ok(ApiResponse<IEnumerable<ProgramacionTurno>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<ProgramacionTurno>>.Fail(ex.Message)); }
    }

    [HttpGet("trabajadores")]
    public async Task<IActionResult> Trabajadores([FromQuery] int? cargo = null, [FromQuery] string? sucursal = null, [FromQuery] string? search = null, [FromQuery] DateTime? desde = null, [FromQuery] DateTime? hasta = null)
    {
        try { var d = (await _repo.TrabajadoresAsync(cargo, sucursal, search, desde, hasta)).ToList(); return Ok(ApiResponse<IEnumerable<ProgramacionTrabajador>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<ProgramacionTrabajador>>.Fail(ex.Message)); }
    }

    [HttpGet("cajas")]
    public async Task<IActionResult> Cajas([FromQuery] string? sucursal = null, [FromQuery] string? zona = null)
    {
        try { var d = (await _repo.CajasAsync(sucursal, zona)).ToList(); return Ok(ApiResponse<IEnumerable<KonSolutionsApi.Common.ComboboxItem>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<KonSolutionsApi.Common.ComboboxItem>>.Fail(ex.Message)); }
    }

    [HttpGet("lineas")]
    public async Task<IActionResult> Lineas()
    {
        try { var d = (await _repo.LineasAsync()).ToList(); return Ok(ApiResponse<IEnumerable<ProgramacionLinea>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<ProgramacionLinea>>.Fail(ex.Message)); }
    }

    [HttpGet("roles")]
    public async Task<IActionResult> Roles()
    {
        try { var d = (await _repo.RolesAsync()).ToList(); return Ok(ApiResponse<IEnumerable<ProgramacionRol>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<ProgramacionRol>>.Fail(ex.Message)); }
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] ProgramacionTurnoClaveDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var err = await _repo.InsertAsync(dto, GetCodUsuario(), GetEstacion());
        return err is null ? StatusCode(201, ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }

    /// <summary>ASIGNAR varios (botón 01, POST): todas las filas en una sola transacción; si una falla no se guarda ninguna.</summary>
    [HttpPost("lote")]
    public async Task<IActionResult> InsertLote([FromBody] ProgramacionAsignarLoteDto dto)
    {
        if (!ModelState.IsValid || dto.ITEMS.Count == 0) return BadRequest(ApiResponse<bool>.Fail("No hay nada que asignar."));
        var err = await _repo.ModificarAsync(Array.Empty<ProgramacionTurnoClaveDto>(), dto.ITEMS, GetCodUsuario(), GetEstacion());
        return err is null ? StatusCode(201, ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }

    /// <summary>MODIFICAR (botón 02, PUT): quita y agrega en una sola transacción.</summary>
    [HttpPut("modificar")]
    public async Task<IActionResult> Modificar([FromBody] ProgramacionModificarDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var err = await _repo.ModificarAsync(dto.QUITAR, dto.AGREGAR, GetCodUsuario(), GetEstacion());
        return err is null ? Ok(ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }

    /// <summary>ELIMINAR un turno programado (botón 03, DELETE): quita varias programaciones, todo o nada.</summary>
    [HttpDelete("lote")]
    public async Task<IActionResult> QuitarLote([FromBody] ProgramacionQuitarLoteDto dto)
    {
        if (!ModelState.IsValid || dto.ITEMS.Count == 0) return BadRequest(ApiResponse<bool>.Fail("No hay nada que eliminar."));
        var err = await _repo.ModificarAsync(dto.ITEMS, Array.Empty<ProgramacionTurnoClaveDto>(), GetCodUsuario(), GetEstacion());
        return err is null ? Ok(ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }

    [HttpDelete("quitar")]
    public async Task<IActionResult> Quitar([FromBody] ProgramacionTurnoClaveDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var err = await _repo.DeleteAsync(dto);
        return err is null ? Ok(ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }

    [HttpPost("copiar")]
    public async Task<IActionResult> Copiar([FromBody] ProgramacionCopiarDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var (r, err) = await _repo.CopiarAsync(dto, GetCodUsuario(), GetEstacion());
        return err is null ? Ok(ApiResponse<ProgramacionCopiarResultado>.Ok(r!)) : BadRequest(ApiResponse<ProgramacionCopiarResultado>.Fail(err));
    }
}
