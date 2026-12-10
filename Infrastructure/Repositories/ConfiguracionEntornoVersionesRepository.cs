using System.Data;
using Dapper;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Versiones del entorno de la configuracion general (script 312): guardar la foto actual con un nombre, aplicarla o eliminarla.</summary>
public class ConfiguracionEntornoVersionesRepository
{
    private readonly IDbConnectionFactory _db;
    public ConfiguracionEntornoVersionesRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;

    public async Task<IEnumerable<ConfiguracionEntornoVersion>> ShowallAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ConfiguracionEntornoVersion>("PROC_ESTANDAR_ENTORNO_VERSIONES_SHOWALL", commandType: SP);
    }

    public async Task<short> GuardarAsync(string nombre, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters(new { DES_VERSION = nombre, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
        p.Add("NUM_VERSION", dbType: DbType.Int16, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("PROC_ESTANDAR_ENTORNO_VERSIONES_GUARDAR", p, commandType: SP);
        return p.Get<short>("NUM_VERSION");
    }

    public async Task AplicarAsync(short num, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_ESTANDAR_ENTORNO_VERSIONES_APLICAR", new { NUM_VERSION = num, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task EliminarAsync(short num)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("PROC_ESTANDAR_ENTORNO_VERSIONES_DELETE", new { NUM_VERSION = num }, commandType: SP);
    }
}
