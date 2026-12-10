using System.Globalization;
using System.Xml.Linq;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services.Ubl;

/// <summary>Genera el XML UBL 2.1 (sin firmar) de una factura (01), boleta (03), nota de credito (07) o nota de debito (08) segun el estandar de SUNAT.
/// Los importes se recalculan de las lineas (por linea: valor de venta, IGV redondeado a 2 decimales) y se comparan con el total del comprobante: si no cuadran se rechaza, para no enviar a SUNAT algo que va a rechazar.</summary>
public static class UblComprobanteGenerador
{
    private static readonly XNamespace Cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
    private static readonly XNamespace Cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
    private static readonly XNamespace Ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";
    private static readonly XNamespace Ds = "http://www.w3.org/2000/09/xmldsig#";
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public const string IdFirma = "SignatureSP";

    /// <summary>Resumen de importes por afectacion: base, IGV y a que tributo de SUNAT va.</summary>
    public record Totales(decimal Gravado, decimal Exonerado, decimal Inafecto, decimal Exportacion, decimal Igv, decimal Total);

    public static Totales CalcularTotales(IEnumerable<LineaComprobanteUbl> lineas)
    {
        decimal grav = 0, exo = 0, ina = 0, exp = 0, igv = 0;
        foreach (var l in lineas)
        {
            var neto = Dos(l.VAL_VENTA);
            switch (Grupo(l.COD_TIPO_AFECTACION_IGV))
            {
                case 'G': grav += neto; igv += Dos(neto * l.TAS_IGV / 100m); break;
                case 'E': exo += neto; break;
                case 'X': exp += neto; break;
                default: ina += neto; break;
            }
        }
        return new Totales(grav, exo, ina, exp, igv, grav + exo + ina + exp + igv);
    }

    /// <summary>10-17 gravado, 20-21 exonerado, 30-37 inafecto, 40 exportacion.</summary>
    private static char Grupo(string cod) => cod.Length >= 1 ? cod[0] switch { '1' => 'G', '2' => 'E', '4' => 'X', _ => 'I' } : 'I';

    public static XDocument Generar(DatosComprobanteUbl d)
    {
        if (string.IsNullOrWhiteSpace(d.EMISOR_RUC) || d.EMISOR_RUC.Length != 11) throw new InvalidOperationException("Falta el RUC del emisor (11 digitos) en la configuracion general.");
        if (string.IsNullOrWhiteSpace(d.EMISOR_RAZON_SOCIAL)) throw new InvalidOperationException("Falta la razon social del emisor en la configuracion general.");
        if (string.IsNullOrWhiteSpace(d.NUM_COMPROBANTE_PAGO) || !d.NUM_COMPROBANTE_PAGO.Contains('-')) throw new InvalidOperationException("El comprobante aun no tiene serie y numero: se emite primero.");
        if (d.Lineas.Count == 0) throw new InvalidOperationException("El comprobante no tiene lineas.");
        var tipo = d.COD_COMPROBANTE_PAGO_SUNAT;
        if (tipo is not (1 or 3 or 7 or 8)) throw new InvalidOperationException("El tipo de comprobante no es factura, boleta, nota de credito ni de debito (codigo SUNAT 01, 03, 07, 08).");
        var nota = tipo is 7 or 8;
        if (nota && (d.ORIGEN_NUM_COMPROBANTE is null || d.ORIGEN_COD_SUNAT is null || string.IsNullOrWhiteSpace(d.COD_TIPO_NOTA) || string.IsNullOrWhiteSpace(d.DES_SUSTENTO_NOTA)))
            throw new InvalidOperationException("La nota necesita el comprobante que corrige, el tipo de nota y el sustento.");
        // el cliente: la factura exige RUC; la boleta sin documento va como "-" (0)
        var docTipo = string.IsNullOrWhiteSpace(d.CLIENTE_DOC_TIPO) ? "0" : d.CLIENTE_DOC_TIPO!.Trim();
        var docNum = string.IsNullOrWhiteSpace(d.CLIENTE_DOC_NUMERO) ? "-" : d.CLIENTE_DOC_NUMERO!.Trim();
        if (tipo == 1 && (docTipo != "6" || docNum.Length != 11)) throw new InvalidOperationException("La factura exige un cliente con RUC (tipo de documento 6 y 11 digitos).");
        foreach (var l in d.Lineas)
        {
            if (l.CAN_PRODUCTO <= 0) throw new InvalidOperationException($"La linea {l.NUM_SECUENCIA} tiene cantidad cero.");
            if (string.IsNullOrWhiteSpace(l.DES_PRODUCTO)) throw new InvalidOperationException($"La linea {l.NUM_SECUENCIA} no tiene descripcion.");
        }
        var t = CalcularTotales(d.Lineas);
        if (Math.Abs(t.Total - d.VAL_TOTAL) > 0.01m)
            throw new InvalidOperationException($"El total del comprobante ({d.VAL_TOTAL.ToString("N2", Inv)}) no cuadra con las lineas mas el IGV ({t.Total.ToString("N2", Inv)}): revisa el tipo de valor de los productos y la matriz de calculo del tipo de operacion.");

        var moneda = string.IsNullOrWhiteSpace(d.COD_MONEDA) ? "PEN" : d.COD_MONEDA.Trim().ToUpperInvariant();
        var raiz = tipo switch { 7 => "CreditNote", 8 => "DebitNote", _ => "Invoice" };
        XNamespace root = $"urn:oasis:names:specification:ubl:schema:xsd:{raiz}-2";
        var hora = d.HOR_EMISION ?? DateTime.Now.TimeOfDay;
        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", null));
        var e = new XElement(root + raiz, new XAttribute(XNamespace.Xmlns + "cac", Cac), new XAttribute(XNamespace.Xmlns + "cbc", Cbc), new XAttribute(XNamespace.Xmlns + "ext", Ext), new XAttribute(XNamespace.Xmlns + "ds", Ds));
        doc.Add(e);
        // aqui va la firma (la agrega el firmador)
        e.Add(new XElement(Ext + "UBLExtensions", new XElement(Ext + "UBLExtension", new XElement(Ext + "ExtensionContent"))));
        e.Add(new XElement(Cbc + "UBLVersionID", "2.1"), new XElement(Cbc + "CustomizationID", "2.0"), new XElement(Cbc + "ID", d.NUM_COMPROBANTE_PAGO),
              new XElement(Cbc + "IssueDate", d.FEC_COMPROBANTE_PAGO.ToString("yyyy-MM-dd", Inv)), new XElement(Cbc + "IssueTime", new DateTime(1, 1, 1).Add(hora).ToString("HH:mm:ss", Inv)));
        if (!nota && d.FEC_VENCIMIENTO is DateTime v) e.Add(new XElement(Cbc + "DueDate", v.ToString("yyyy-MM-dd", Inv)));
        if (!nota) e.Add(new XElement(Cbc + "InvoiceTypeCode", new XAttribute("listID", string.IsNullOrWhiteSpace(d.COD_TIPO_OPERACION_SUNAT) ? "0101" : d.COD_TIPO_OPERACION_SUNAT), new XAttribute("listAgencyName", "PE:SUNAT"), new XAttribute("listName", "Tipo de Documento"), tipo.ToString("00")));
        e.Add(new XElement(Cbc + "Note", new XAttribute("languageLocaleID", "1000"), new XCData(NumeroALetras.Monto(t.Total, moneda))));
        if (!string.IsNullOrWhiteSpace(d.DES_OBSERVACION) && !nota) e.Add(new XElement(Cbc + "Note", new XCData(d.DES_OBSERVACION!.Trim())));
        e.Add(new XElement(Cbc + "DocumentCurrencyCode", moneda));
        if (!nota) e.Add(new XElement(Cbc + "LineCountNumeric", d.Lineas.Count));
        if (nota)
        {
            e.Add(new XElement(Cac + "DiscrepancyResponse", new XElement(Cbc + "ReferenceID", d.ORIGEN_NUM_COMPROBANTE), new XElement(Cbc + "ResponseCode", d.COD_TIPO_NOTA), new XElement(Cbc + "Description", new XCData(d.DES_SUSTENTO_NOTA!.Trim()))));
            e.Add(new XElement(Cac + "BillingReference", new XElement(Cac + "InvoiceDocumentReference", new XElement(Cbc + "ID", d.ORIGEN_NUM_COMPROBANTE), new XElement(Cbc + "DocumentTypeCode", d.ORIGEN_COD_SUNAT!.Value.ToString("00")))));
        }
        // firma: referencia a la firma digital del emisor
        e.Add(new XElement(Cac + "Signature", new XElement(Cbc + "ID", d.EMISOR_RUC),
            new XElement(Cac + "SignatoryParty", new XElement(Cac + "PartyIdentification", new XElement(Cbc + "ID", d.EMISOR_RUC)), new XElement(Cac + "PartyName", new XElement(Cbc + "Name", new XCData(d.EMISOR_RAZON_SOCIAL)))),
            new XElement(Cac + "DigitalSignatureAttachment", new XElement(Cac + "ExternalReference", new XElement(Cbc + "URI", "#" + IdFirma)))));
        // emisor
        var dir = new XElement(Cac + "RegistrationAddress", new XElement(Cbc + "AddressTypeCode", string.IsNullOrWhiteSpace(d.EMISOR_COD_ESTABLECIMIENTO) ? "0000" : d.EMISOR_COD_ESTABLECIMIENTO));
        if (!string.IsNullOrWhiteSpace(d.EMISOR_UBIGEO)) dir.AddFirst(new XElement(Cbc + "ID", d.EMISOR_UBIGEO));
        if (!string.IsNullOrWhiteSpace(d.EMISOR_DOMICILIO)) dir.Add(new XElement(Cac + "AddressLine", new XElement(Cbc + "Line", new XCData(d.EMISOR_DOMICILIO!))));
        dir.Add(new XElement(Cac + "Country", new XElement(Cbc + "IdentificationCode", "PE")));
        e.Add(new XElement(Cac + "AccountingSupplierParty", new XElement(Cac + "Party",
            new XElement(Cac + "PartyIdentification", new XElement(Cbc + "ID", new XAttribute("schemeID", "6"), d.EMISOR_RUC)),
            new XElement(Cac + "PartyName", new XElement(Cbc + "Name", new XCData(string.IsNullOrWhiteSpace(d.EMISOR_NOMBRE_COMERCIAL) ? d.EMISOR_RAZON_SOCIAL : d.EMISOR_NOMBRE_COMERCIAL!))),
            new XElement(Cac + "PartyLegalEntity", new XElement(Cbc + "RegistrationName", new XCData(d.EMISOR_RAZON_SOCIAL)), dir))));
        // cliente
        e.Add(new XElement(Cac + "AccountingCustomerParty", new XElement(Cac + "Party",
            new XElement(Cac + "PartyIdentification", new XElement(Cbc + "ID", new XAttribute("schemeID", docTipo), docNum)),
            new XElement(Cac + "PartyLegalEntity", new XElement(Cbc + "RegistrationName", new XCData(string.IsNullOrWhiteSpace(d.CLIENTE_NOMBRE) ? "CLIENTE VARIOS" : d.CLIENTE_NOMBRE!.Trim()))))));
        // tributos del comprobante
        var igvSub = new List<XElement>();
        if (t.Gravado > 0 || t.Igv > 0) igvSub.Add(Subtotal(moneda, t.Gravado, t.Igv, "1000", "IGV", "VAT"));
        if (t.Exonerado > 0) igvSub.Add(Subtotal(moneda, t.Exonerado, 0, "9997", "EXO", "VAT"));
        if (t.Inafecto > 0) igvSub.Add(Subtotal(moneda, t.Inafecto, 0, "9998", "INA", "FRE"));
        if (t.Exportacion > 0) igvSub.Add(Subtotal(moneda, t.Exportacion, 0, "9995", "EXP", "FRE"));
        e.Add(new XElement(Cac + "TaxTotal", Monto("TaxAmount", moneda, t.Igv), igvSub));
        var baseTotal = t.Gravado + t.Exonerado + t.Inafecto + t.Exportacion;
        e.Add(new XElement(Cac + (tipo == 8 ? "RequestedMonetaryTotal" : "LegalMonetaryTotal"),
            Monto("LineExtensionAmount", moneda, baseTotal), Monto("TaxInclusiveAmount", moneda, t.Total), Monto("PayableAmount", moneda, t.Total)));
        // lineas
        var nombreLinea = tipo switch { 7 => "CreditNoteLine", 8 => "DebitNoteLine", _ => "InvoiceLine" };
        var nombreCant = tipo switch { 7 => "CreditedQuantity", 8 => "DebitedQuantity", _ => "InvoicedQuantity" };
        var n = 0;
        foreach (var l in d.Lineas.OrderBy(x => x.NUM_SECUENCIA))
        {
            n++;
            var neto = Dos(l.VAL_VENTA);
            var grupo = Grupo(l.COD_TIPO_AFECTACION_IGV);
            var igvL = grupo == 'G' ? Dos(neto * l.TAS_IGV / 100m) : 0m;
            var valorUnit = l.PRE_UNITARIO;
            var precioConIgv = grupo == 'G' ? valorUnit * (1 + l.TAS_IGV / 100m) : valorUnit;
            var (idTrib, nomTrib, codTrib) = grupo switch { 'G' => ("1000", "IGV", "VAT"), 'E' => ("9997", "EXO", "VAT"), 'X' => ("9995", "EXP", "FRE"), _ => ("9998", "INA", "FRE") };
            var linea = new XElement(Cac + nombreLinea, new XElement(Cbc + "ID", n),
                new XElement(Cbc + nombreCant, new XAttribute("unitCode", l.COD_UNIDAD_MEDIDA_SUNAT), Cant(l.CAN_PRODUCTO)),
                Monto("LineExtensionAmount", moneda, neto),
                new XElement(Cac + "PricingReference", new XElement(Cac + "AlternativeConditionPrice", Monto("PriceAmount", moneda, precioConIgv, 10), new XElement(Cbc + "PriceTypeCode", "01"))));
            if (l.VAL_DESCUENTO > 0)
                linea.Add(new XElement(Cac + "AllowanceCharge", new XElement(Cbc + "ChargeIndicator", "false"), new XElement(Cbc + "AllowanceChargeReasonCode", "00"),
                    Monto("Amount", moneda, l.VAL_DESCUENTO), Monto("BaseAmount", moneda, Dos(l.CAN_PRODUCTO * valorUnit))));
            linea.Add(new XElement(Cac + "TaxTotal", Monto("TaxAmount", moneda, igvL),
                new XElement(Cac + "TaxSubtotal", Monto("TaxableAmount", moneda, neto), Monto("TaxAmount", moneda, igvL),
                    new XElement(Cac + "TaxCategory", new XElement(Cbc + "Percent", (grupo == 'G' ? l.TAS_IGV : 0m).ToString("0.##", Inv)), new XElement(Cbc + "TaxExemptionReasonCode", l.COD_TIPO_AFECTACION_IGV),
                        new XElement(Cac + "TaxScheme", new XElement(Cbc + "ID", idTrib), new XElement(Cbc + "Name", nomTrib), new XElement(Cbc + "TaxTypeCode", codTrib))))),
                new XElement(Cac + "Item", new XElement(Cbc + "Description", new XCData(l.DES_PRODUCTO!.Trim())), string.IsNullOrWhiteSpace(l.COD_PRODUCTO) ? null : new XElement(Cac + "SellersItemIdentification", new XElement(Cbc + "ID", l.COD_PRODUCTO))),
                new XElement(Cac + "Price", Monto("PriceAmount", moneda, valorUnit, 10)));
            e.Add(linea);
        }
        return doc;
    }

    private static XElement Subtotal(string moneda, decimal baseImp, decimal igv, string id, string nombre, string codigo) =>
        new(Cac + "TaxSubtotal", Monto("TaxableAmount", moneda, baseImp), Monto("TaxAmount", moneda, igv),
            new XElement(Cac + "TaxCategory", new XElement(Cac + "TaxScheme", new XElement(Cbc + "ID", id), new XElement(Cbc + "Name", nombre), new XElement(Cbc + "TaxTypeCode", codigo))));

    private static XElement Monto(string nombre, string moneda, decimal valor, int decimales = 2) =>
        new(Cbc + nombre, new XAttribute("currencyID", moneda), valor.ToString("F" + decimales, Inv));

    private static string Cant(decimal c) => c.ToString("0.##########", Inv);
    private static decimal Dos(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
}
