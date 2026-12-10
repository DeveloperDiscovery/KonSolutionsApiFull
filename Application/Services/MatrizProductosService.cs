using Microsoft.Data.SqlClient;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.Application.Services;

public class MatrizProductosService : IMatrizProductosService
{
    private const string Programa = "KonSolutionsApi";
    private const string Clase = nameof(MatrizProductosService);
    private static readonly string[] Niveles = { "GRU", "FAM", "SUB" };
    private readonly IMatrizProductosRepository _repo;
    private readonly ErrorLogService _log;
    public MatrizProductosService(IMatrizProductosRepository repo, ErrorLogService log) { _repo = repo; _log = log; }

    // 50890 / 50891 (una sola bandera, solo bienes) y 16 (RAISERROR del nivel) son validaciones: se devuelven como mensaje.
    private static bool EsValidacion(SqlException ex) => ex.Number is 50890 or 50891 || ex.Class == 16 && ex.Number == 50000;

    public async Task<ApiResponse<IEnumerable<MatrizProductoFila>>> ListarAsync(string nivel)
    {
        nivel = (nivel ?? "").Trim().ToUpperInvariant();
        if (!Niveles.Contains(nivel)) return ApiResponse<IEnumerable<MatrizProductoFila>>.Fail("El nivel debe ser GRU, FAM o SUB.");
        try { var d = (await _repo.ListarAsync(nivel)).ToList(); return ApiResponse<IEnumerable<MatrizProductoFila>>.Ok(d, total: d.Count); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(ListarAsync)); return ApiResponse<IEnumerable<MatrizProductoFila>>.Fail(ex.Message); }
    }

    public async Task<ApiResponse<MatrizProductosGuardado>> GuardarAsync(MatrizProductosGuardarDto dto, string codUsuario, string codEstacion)
    {
        var nivel = (dto.NIVEL ?? "").Trim().ToUpperInvariant();
        if (!Niveles.Contains(nivel)) return ApiResponse<MatrizProductosGuardado>.Fail("El nivel debe ser GRU, FAM o SUB.");
        if (dto.FILAS is null || dto.FILAS.Count == 0) return ApiResponse<MatrizProductosGuardado>.Ok(new MatrizProductosGuardado());
        try { return ApiResponse<MatrizProductosGuardado>.Ok(await _repo.GuardarAsync(nivel, dto.FILAS, codUsuario, codEstacion)); }
        catch (SqlException ex) when (EsValidacion(ex)) { return ApiResponse<MatrizProductosGuardado>.Fail(ex.Message); }
        catch (Exception ex) { _log.LogError(ex, Programa, Clase, nameof(GuardarAsync)); return ApiResponse<MatrizProductosGuardado>.Fail(ex.Message); }
    }
}
