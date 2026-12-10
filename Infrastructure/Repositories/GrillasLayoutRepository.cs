using System.Data;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class GrillasLayoutRepository : IGrillasLayoutRepository
{
    private readonly IDbConnectionFactory _db;
    public GrillasLayoutRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<GrillaLayout>> ListarAsync(string codUsuario)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<GrillaLayout>(SP.SCHEMAEstandar.GrillasLayout.Listar,
            new { COD_USUARIO = codUsuario }, commandType: CommandType.StoredProcedure);
    }

    public async Task GuardarAsync(string codUsuario, string codGrilla, string desLayout)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(SP.SCHEMAEstandar.GrillasLayout.Guardar,
            new { COD_USUARIO = codUsuario, COD_GRILLA = codGrilla, DES_LAYOUT = desLayout }, commandType: CommandType.StoredProcedure);
    }

    public async Task RestablecerAsync(string codUsuario, string? codGrilla)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(SP.SCHEMAEstandar.GrillasLayout.Restablecer,
            new { COD_USUARIO = codUsuario, COD_GRILLA = codGrilla }, commandType: CommandType.StoredProcedure);
    }
}
