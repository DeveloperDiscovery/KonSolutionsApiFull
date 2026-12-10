using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Matrices de grupos, familias y sub familias de productos (script SQL 244).</summary>
public class MatrizProductosRepository : IMatrizProductosRepository
{
    private readonly IDbConnectionFactory _db;
    public MatrizProductosRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<MatrizProductoFila>> ListarAsync(string nivel)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<MatrizProductoFila>("PROC_ESTANDAR_MATRIZ_PRODUCTOS_LISTAR", new { NIVEL = nivel }, commandType: CommandType.StoredProcedure);
    }

    public async Task<MatrizProductosGuardado> GuardarAsync(string nivel, IEnumerable<MatrizProductoFila> filas, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        // los logicos viajan siempre (true / false): lo no marcado se guarda como FALSE
        var json = JsonSerializer.Serialize(filas);
        return await conn.QueryFirstAsync<MatrizProductosGuardado>("PROC_ESTANDAR_MATRIZ_PRODUCTOS_GUARDAR",
            new { NIVEL = nivel, FILAS = json, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: CommandType.StoredProcedure);
    }
}
