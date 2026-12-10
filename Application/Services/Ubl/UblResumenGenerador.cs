using System.Globalization;
using System.Xml.Linq;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services.Ubl;

/// <summary>Genera el XML (sin firmar) del RESUMEN DIARIO de boletas (SummaryDocuments-1) y de la COMUNICACION DE BAJA (VoidedDocuments-1).</summary>
public static class UblResumenGenerador
{
    private static readonly XNamespace Cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
    private static readonly XNamespace Cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
    private static readonly XNamespace Ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";
    private static readonly XNamespace Ds = "http://www.w3.org/2000/09/xmldsig#";
    private static readonly XNamespace Sac = "urn:sunat:names:specification:ubl:peru:schema:xsd:SunatAggregateComponents-1";
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static XDocument Generar(DatosResumenUbl d)
    {
        if (d.EMISOR_RUC.Length != 11) throw new InvalidOperationException("Falta el RUC del emisor (11 digitos) en la configuracion general.");
        if (string.IsNullOrWhiteSpace(d.EMISOR_RAZON_SOCIAL)) throw new InvalidOperationException("Falta la razon social del emisor en la configuracion general.");
        if (d.Lineas.Count == 0) throw new InvalidOperationException("El lote no tiene comprobantes.");
        var baja = d.COD_TIPO == "RA";
        XNamespace root = baja ? "urn:sunat:names:specification:ubl:peru:schema:xsd:VoidedDocuments-1" : "urn:sunat:names:specification:ubl:peru:schema:xsd:SummaryDocuments-1";
        var e = new XElement(root + (baja ? "VoidedDocuments" : "SummaryDocuments"), new XAttribute(XNamespace.Xmlns + "cac", Cac), new XAttribute(XNamespace.Xmlns + "cbc", Cbc), new XAttribute(XNamespace.Xmlns + "ext", Ext),
            new XAttribute(XNamespace.Xmlns + "ds", Ds), new XAttribute(XNamespace.Xmlns + "sac", Sac));
        e.Add(new XElement(Ext + "UBLExtensions", new XElement(Ext + "UBLExtension", new XElement(Ext + "ExtensionContent"))),
            new XElement(Cbc + "UBLVersionID", "2.0"), new XElement(Cbc + "CustomizationID", baja ? "1.0" : "1.1"), new XElement(Cbc + "ID", d.DES_IDENTIFICADOR),
            new XElement(Cbc + "ReferenceDate", d.FEC_REFERENCIA.ToString("yyyy-MM-dd", Inv)), new XElement(Cbc + "IssueDate", d.FEC_GENERACION.ToString("yyyy-MM-dd", Inv)),
            new XElement(Cac + "Signature", new XElement(Cbc + "ID", d.EMISOR_RUC),
                new XElement(Cac + "SignatoryParty", new XElement(Cac + "PartyIdentification", new XElement(Cbc + "ID", d.EMISOR_RUC)), new XElement(Cac + "PartyName", new XElement(Cbc + "Name", new XCData(d.EMISOR_RAZON_SOCIAL)))),
                new XElement(Cac + "DigitalSignatureAttachment", new XElement(Cac + "ExternalReference", new XElement(Cbc + "URI", "#" + UblComprobanteGenerador.IdFirma)))),
            new XElement(Cac + "AccountingSupplierParty", new XElement(Cbc + "CustomerAssignedAccountID", d.EMISOR_RUC), new XElement(Cbc + "AdditionalAccountID", "6"),
                new XElement(Cac + "Party", new XElement(Cac + "PartyLegalEntity", new XElement(Cbc + "RegistrationName", new XCData(d.EMISOR_RAZON_SOCIAL))))));
        foreach (var l in d.Lineas.OrderBy(x => x.NUM_LINEA))
        {
            var (serie, numero) = Partir(l.NUM_COMPROBANTE_PAGO);
            if (baja)
            {
                e.Add(new XElement(Sac + "VoidedDocumentsLine", new XElement(Cbc + "LineID", l.NUM_LINEA), new XElement(Cbc + "DocumentTypeCode", l.COD_COMPROBANTE_PAGO_SUNAT.ToString("00")),
                    new XElement(Sac + "DocumentSerialID", serie), new XElement(Sac + "DocumentNumberID", numero), new XElement(Sac + "VoidReasonDescription", new XCData(string.IsNullOrWhiteSpace(l.DES_MOTIVO) ? "Anulacion" : l.DES_MOTIVO!))));
                continue;
            }
            var m = l.COD_MONEDA;
            var linea = new XElement(Sac + "SummaryDocumentsLine", new XElement(Cbc + "LineID", l.NUM_LINEA), new XElement(Cbc + "DocumentTypeCode", l.COD_COMPROBANTE_PAGO_SUNAT.ToString("00")), new XElement(Cbc + "ID", $"{serie}-{numero}"),
                new XElement(Cac + "AccountingCustomerParty", new XElement(Cbc + "CustomerAssignedAccountID", string.IsNullOrWhiteSpace(l.CLIENTE_DOC_NUMERO) ? "-" : l.CLIENTE_DOC_NUMERO), new XElement(Cbc + "AdditionalAccountID", string.IsNullOrWhiteSpace(l.CLIENTE_DOC_TIPO) ? "0" : l.CLIENTE_DOC_TIPO)));
            if (l.COD_COMPROBANTE_PAGO_SUNAT is 7 or 8 && l.ORIGEN_NUM_COMPROBANTE is not null && l.ORIGEN_COD_SUNAT is int oc)
            {
                var (os, on) = Partir(l.ORIGEN_NUM_COMPROBANTE);
                linea.Add(new XElement(Cac + "BillingReference", new XElement(Cac + "InvoiceDocumentReference", new XElement(Cbc + "ID", $"{os}-{on}"), new XElement(Cbc + "DocumentTypeCode", oc.ToString("00")))));
            }
            linea.Add(new XElement(Cac + "Status", new XElement(Cbc + "ConditionCode", l.COD_CONDICION)), new XElement(Sac + "TotalAmount", new XAttribute("currencyID", m), Dec(l.Total)));
            if (l.Gravado > 0) linea.Add(Pago(m, l.Gravado, "01"));
            if (l.Exonerado > 0) linea.Add(Pago(m, l.Exonerado, "02"));
            if (l.Inafecto > 0) linea.Add(Pago(m, l.Inafecto, "03"));
            linea.Add(new XElement(Cac + "TaxTotal", new XElement(Cbc + "TaxAmount", new XAttribute("currencyID", m), Dec(l.Igv)),
                new XElement(Cac + "TaxSubtotal", new XElement(Cbc + "TaxAmount", new XAttribute("currencyID", m), Dec(l.Igv)),
                    new XElement(Cac + "TaxCategory", new XElement(Cac + "TaxScheme", new XElement(Cbc + "ID", "1000"), new XElement(Cbc + "Name", "IGV"), new XElement(Cbc + "TaxTypeCode", "VAT"))))));
            e.Add(linea);
        }
        return new XDocument(new XDeclaration("1.0", "UTF-8", null), e);
    }

    /// <summary>"B001-00000007" -> ("B001", "7"): SUNAT pide el correlativo sin ceros a la izquierda.</summary>
    public static (string Serie, string Numero) Partir(string numero)
    {
        var i = numero.IndexOf('-');
        if (i <= 0) throw new InvalidOperationException($"El numero de comprobante '{numero}' no tiene serie y correlativo.");
        var n = numero[(i + 1)..].TrimStart('0'); return (numero[..i], n.Length == 0 ? "0" : n);
    }

    private static XElement Pago(string m, decimal v, string codigo) => new(Sac + "BillingPayment", new XElement(Cbc + "PaidAmount", new XAttribute("currencyID", m), Dec(v)), new XElement(Cbc + "InstructionID", codigo));
    private static string Dec(decimal v) => v.ToString("F2", Inv);
}
