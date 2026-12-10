using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Tipos de conceptos financieros y conceptos financieros (script 363). Altas y cambios van al mismo SP (actualiza y, si no existe, inserta).</summary>
public class ConceptosFinancierosRepository : IConceptosFinancierosRepository
{
    private readonly IDbConnectionFactory _db;
    public ConceptosFinancierosRepository(IDbConnectionFactory db) => _db = db;
    private const CommandType SP = CommandType.StoredProcedure;
    private static string? N(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    private const string PTipos = "PROC_FINANZAS_TIPOS_CONCEPTOS_FINANCIEROS_", PConceptos = "PROC_FINANZAS_CONCEPTOS_FINANCIEROS_";

    public async Task<List<TipoConceptoFinanciero>> TiposAsync(string? search)
    {
        using var conn = _db.CreateConnection();
        return string.IsNullOrWhiteSpace(search) ? (await conn.QueryAsync<TipoConceptoFinanciero>(PTipos + "SHOWALL", commandType: SP)).ToList()
            : (await conn.QueryAsync<TipoConceptoFinanciero>(PTipos + "SEARCH", new { SEARCH = search.Trim() }, commandType: SP)).ToList();
    }
    public async Task<TipoConceptoFinanciero?> TipoAsync(string cod)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<TipoConceptoFinanciero>(PTipos + "SHOWBYID", new { COD_TIPO_CONCEPTO_FINANCIERO = cod }, commandType: SP);
    }
    public async Task<List<ComboboxItem>> TiposComboboxAsync()
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<ComboboxItem>(PTipos + "COMBOBOX", commandType: SP)).ToList();
    }
    public Task<WriteResult> TipoGuardarAsync(TipoConceptoFinancieroDto d, string codUsuario, string codEstacion)
        => Escribir(PTipos + "INSERT", new { COD_TIPO_CONCEPTO_FINANCIERO = N(d.COD_TIPO_CONCEPTO_FINANCIERO), DES_TIPO_CONCEPTO_FINANCIERO = N(d.DES_TIPO_CONCEPTO_FINANCIERO), COD_USUARIO = codUsuario, COD_ESTACION = codEstacion });
    public Task<WriteResult> TipoEliminarAsync(string cod) => Escribir(PTipos + "DELETE", new { COD_TIPO_CONCEPTO_FINANCIERO = cod });

    public async Task<List<ConceptoFinanciero>> ConceptosAsync(string tipo)
    {
        using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<ConceptoFinanciero>(PConceptos + "SHOWBYTIPO", new { COD_TIPO_CONCEPTO_FINANCIERO = tipo }, commandType: SP)).ToList();
    }
    public async Task<ConceptoFinanciero?> ConceptoAsync(string tipo, string cod)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<ConceptoFinanciero>(PConceptos + "SHOWBYID", new { COD_TIPO_CONCEPTO_FINANCIERO = tipo, COD_CONCEPTO_FINANCIERO = cod }, commandType: SP);
    }
    public Task<WriteResult> ConceptoGuardarAsync(ConceptoFinancieroDto d, string codUsuario, string codEstacion)
        => Escribir(PConceptos + "INSERT", new
        {
            COD_TIPO_CONCEPTO_FINANCIERO = N(d.COD_TIPO_CONCEPTO_FINANCIERO), COD_CONCEPTO_FINANCIERO = N(d.COD_CONCEPTO_FINANCIERO), DES_CONCEPTO_FINANCIERO = N(d.DES_CONCEPTO_FINANCIERO),
            COD_CLASE_OPERACION = N(d.COD_CLASE_OPERACION), COD_TIPO_OPERACION = N(d.COD_TIPO_OPERACION), COD_CUENTA_CONTABLE = N(d.COD_CUENTA_CONTABLE), COD_CENTRO_COSTO = N(d.COD_CENTRO_COSTO), COD_PRODUCTO_GASTO = N(d.COD_PRODUCTO_GASTO), d.VAL_TOPE_SIN_COMPROBANTE, d.NUM_ORDEN, d.FLG_POS,
            d.COD_TIPO_ESTADO, d.COD_ESTADO, COD_USUARIO = codUsuario, COD_ESTACION = codEstacion
        });
    public Task<WriteResult> ConceptoEliminarAsync(string tipo, string cod) => Escribir(PConceptos + "DELETE", new { COD_TIPO_CONCEPTO_FINANCIERO = tipo, COD_CONCEPTO_FINANCIERO = cod });

    private async Task<WriteResult> Escribir(string sp, object p)
    {
        using var conn = _db.CreateConnection();
        try { return await conn.QueryFirstOrDefaultAsync<WriteResult>(sp, p, commandType: SP) ?? new WriteResult { Estado = "OK", AffectedRows = 1 }; }
        catch (SqlException ex) { return new WriteResult { Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number, ErrorProcedure = sp, SqlSentence = SqlSentenceHelper.Build(sp, p) }; }
    }
}
