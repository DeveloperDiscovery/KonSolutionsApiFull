using System.Data;
using System.Text.Json;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Ingenieria;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Variantes de los componentes de una versión de diseño (script 386).</summary>
public class DisenosComponenteVariantesRepository : IDisenosComponenteVariantesRepository
{
    private readonly IDbConnectionFactory _db;
    public DisenosComponenteVariantesRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;

    private class VarFila { public string COD_SECTOR_PRODUCTO { get; set; } = ""; public string COD_COMPONENTE_PRODUCTO { get; set; } = ""; public int COD_VARIANTE { get; set; } }
    private class InsFila : DisenoVarianteInsumo { public string COD_SECTOR_PRODUCTO { get; set; } = ""; public string COD_COMPONENTE_PRODUCTO { get; set; } = ""; public int COD_VARIANTE { get; set; } public int NUM_SECUENCIA { get; set; } }
    private class ColFila : DisenoVarianteColor { public string COD_SECTOR_PRODUCTO { get; set; } = ""; public string COD_COMPONENTE_PRODUCTO { get; set; } = ""; public int COD_VARIANTE { get; set; } }

    public async Task<List<DisenoComponenteVariante>> ShowallAsync(string codDiseno, int numVersion, string? codSector, string? codComponente)
    {
        using var conn = _db.CreateConnection();
        using var g = await conn.QueryMultipleAsync("PROC_INGENIERIA_DISENOS_COMPONENTE_VARIANTES_SHOWALL", new { COD_DISENO = codDiseno, NUM_VERSION = numVersion, COD_SECTOR_PRODUCTO = codSector, COD_COMPONENTE_PRODUCTO = codComponente }, commandType: SP);
        var vars = (await g.ReadAsync<DisenoComponenteVariante>()).ToList();
        var ins = (await g.ReadAsync<InsFila>()).ToList(); var cols = (await g.ReadAsync<ColFila>()).ToList();
        foreach (var v in vars)
        {
            v.INSUMOS = ins.Where(i => i.COD_SECTOR_PRODUCTO == v.COD_SECTOR_PRODUCTO && i.COD_COMPONENTE_PRODUCTO == v.COD_COMPONENTE_PRODUCTO && i.COD_VARIANTE == v.COD_VARIANTE).OrderBy(i => i.NUM_SECUENCIA).Cast<DisenoVarianteInsumo>().ToList();
            v.COLORES = cols.Where(c => c.COD_SECTOR_PRODUCTO == v.COD_SECTOR_PRODUCTO && c.COD_COMPONENTE_PRODUCTO == v.COD_COMPONENTE_PRODUCTO && c.COD_VARIANTE == v.COD_VARIANTE).Cast<DisenoVarianteColor>().ToList();
        }
        return vars;
    }

    public async Task GuardarAsync(DisenoComponenteVariantesGuardarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var json = JsonSerializer.Serialize(dto.VARIANTES.Select(v => new
        {
            v.DES_VARIANTE, v.COD_RUTA_PRODUCCION,
            COLORES = v.COLORES.Select(c => new { E = c.COD_ESPECIFICACION_TECNICA, I = c.COD_ITEM_TECNICO }),
            INSUMOS = v.INSUMOS.Select(i => new { i.COD_PRODUCTO_COMPONENTE, i.COD_UNIDAD_MEDIDA, i.CAN_CONSUMO, i.TAS_MERMA, i.PRE_UNITARIO })
        }));
        await conn.ExecuteAsync("PROC_INGENIERIA_DISENOS_COMPONENTE_VARIANTES_GUARDAR", new { dto.COD_DISENO, dto.NUM_VERSION, dto.COD_SECTOR_PRODUCTO, dto.COD_COMPONENTE_PRODUCTO, VARIANTES = json, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion }, commandType: SP);
    }

    public async Task<List<DisenoVarianteColor>> ColoresAsync(string codDiseno, int numVersion)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<DisenoVarianteColor>("PROC_INGENIERIA_DISENOS_COMPONENTE_VARIANTES_COLORES", new { COD_DISENO = codDiseno, NUM_VERSION = numVersion }, commandType: SP)).ToList();
    }
}
