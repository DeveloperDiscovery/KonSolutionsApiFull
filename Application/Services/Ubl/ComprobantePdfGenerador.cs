using System.Globalization;
using KonSolutionsApi.Application.Reportes;
using KonSolutionsApi.Domain.Models.Comercial;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace KonSolutionsApi.Application.Services.Ubl;

/// <summary>Representacion impresa (PDF A4) del comprobante electronico: emisor, tipo y numero, cliente, lineas, totales, monto en letras, hash y codigo QR con el formato de SUNAT.</summary>
public static class ComprobantePdfGenerador
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>Contenido del QR: RUC | tipo | serie | numero | IGV | total | fecha | tipo doc cliente | num doc cliente |</summary>
    public static string TextoQr(DatosComprobanteUbl d, UblComprobanteGenerador.Totales t)
    {
        var (serie, numero) = UblResumenGenerador.Partir(d.NUM_COMPROBANTE_PAGO);
        return string.Join("|", d.EMISOR_RUC, d.COD_COMPROBANTE_PAGO_SUNAT.ToString("00"), serie, d.NUM_COMPROBANTE_PAGO[(d.NUM_COMPROBANTE_PAGO.IndexOf('-') + 1)..], t.Igv.ToString("F2", Inv), t.Total.ToString("F2", Inv),
            d.FEC_COMPROBANTE_PAGO.ToString("yyyy-MM-dd", Inv), string.IsNullOrWhiteSpace(d.CLIENTE_DOC_TIPO) ? "0" : d.CLIENTE_DOC_TIPO, string.IsNullOrWhiteSpace(d.CLIENTE_DOC_NUMERO) ? "-" : d.CLIENTE_DOC_NUMERO) + "|";
    }

    public static string Titulo(int sunat) => sunat switch { 1 => "FACTURA ELECTRONICA", 3 => "BOLETA DE VENTA ELECTRONICA", 7 => "NOTA DE CREDITO ELECTRONICA", 8 => "NOTA DE DEBITO ELECTRONICA", _ => "COMPROBANTE" };

    public static byte[] Generar(DatosComprobanteUbl d, string? hash)
    {
        if (string.IsNullOrWhiteSpace(d.NUM_COMPROBANTE_PAGO) || !d.NUM_COMPROBANTE_PAGO.Contains('-')) throw new InvalidOperationException("El comprobante aun no tiene serie y numero: se emite primero.");
        ReporteFuentesPdf.Asegurar();
        var t = UblComprobanteGenerador.CalcularTotales(d.Lineas);
        var doc = new PdfDocument(); doc.Info.Title = $"{Titulo(d.COD_COMPROBANTE_PAGO_SUNAT)} {d.NUM_COMPROBANTE_PAGO}";
        var page = doc.AddPage(); page.Size = PdfSharp.PageSize.A4;
        var g = XGraphics.FromPdfPage(page);
        var fN = new XFont(ReporteFuentesPdf.Familia, 9, XFontStyleEx.Regular); var fB = new XFont(ReporteFuentesPdf.Familia, 9, XFontStyleEx.Bold); var fT = new XFont(ReporteFuentesPdf.Familia, 13, XFontStyleEx.Bold); var fC = new XFont(ReporteFuentesPdf.Familia, 7, XFontStyleEx.Regular);
        double L = 40, R = page.Width.Point - 40, y = 40;
        void Txt(string s, double x, double yy, XFont f, XStringFormat? fmt = null) => g.DrawString(s ?? "", f, XBrushes.Black, new XPoint(x, yy), fmt ?? XStringFormats.TopLeft);
        void TxtD(string s, double xDer, double yy, XFont f) => g.DrawString(s ?? "", f, XBrushes.Black, new XPoint(xDer, yy), XStringFormats.TopRight);
        string Ajustar(string s, XFont f, double ancho) { s ??= ""; if (g.MeasureString(s, f).Width <= ancho) return s; while (s.Length > 1 && g.MeasureString(s + "~", f).Width > ancho) s = s[..^1]; return s + "~"; }
        List<string> Lineas(string s, XFont f, double ancho, int max)
        {
            var res = new List<string>(); var actual = "";
            foreach (var w in (s ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var prueba = actual.Length == 0 ? w : actual + " " + w;
                if (g.MeasureString(prueba, f).Width <= ancho || actual.Length == 0) actual = prueba; else { res.Add(actual); actual = w; }
            }
            if (actual.Length > 0) res.Add(actual);
            if (res.Count > max) { var resto = string.Join(" ", res.Skip(max - 1)); res = res.Take(max - 1).ToList(); res.Add(Ajustar(resto, f, ancho)); }
            return res.Select(x => Ajustar(x, f, ancho)).ToList();
        }
        string Cortar(string s, int n) => string.IsNullOrEmpty(s) ? "" : s.Length <= n ? s : s[..(n - 1)] + "~";

        // logo de la empresa (a la izquierda, dentro de un recuadro de 110 x 56) y el nombre a su derecha
        double xTexto = L;
        if (d.EMISOR_LOGO is { Length: > 0 })
        {
            try
            {
                using var img = XImage.FromStream(new MemoryStream(d.EMISOR_LOGO));
                double esc = Math.Min(73.0 / img.PointWidth, 37.0 / img.PointHeight), w = img.PointWidth * esc, h = img.PointHeight * esc;
                g.DrawImage(img, L, 40 + (37 - h) / 2, w, h); xTexto = L + w + 10;
            }
            catch { /* un logo que no se puede leer no impide imprimir el comprobante */ }
        }
        // el nombre y el domicilio no pasan al recuadro del RUC: se parten en lineas dentro del ancho que queda a su izquierda
        double anchoEmisor = (R - 190 - 12) - xTexto;
        foreach (var ln in Lineas(d.EMISOR_RAZON_SOCIAL, fT, anchoEmisor, 2)) { Txt(ln, xTexto, y, fT); y += 17; }
        if (!string.IsNullOrWhiteSpace(d.EMISOR_DOMICILIO)) foreach (var ln in Lineas(d.EMISOR_DOMICILIO!, fN, anchoEmisor, 2)) { Txt(ln, xTexto, y, fN); y += 12; }
        // recuadro del tipo y numero
        g.DrawRectangle(XPens.Black, new XRect(R - 190, 36, 190, 62));
        Txt("RUC " + d.EMISOR_RUC, R - 95, 42, fB, XStringFormats.TopCenter); Txt(Titulo(d.COD_COMPROBANTE_PAGO_SUNAT), R - 95, 58, fB, XStringFormats.TopCenter); Txt(d.NUM_COMPROBANTE_PAGO, R - 95, 76, fT, XStringFormats.TopCenter);
        y = Math.Max(y, 110) + 6;
        Txt("Fecha de emision: " + d.FEC_COMPROBANTE_PAGO.ToString("dd/MM/yyyy", Inv), L, y, fN); Txt("Moneda: " + d.COD_MONEDA, R - 120, y, fN); y += 13;
        Txt("Cliente: " + Cortar(d.CLIENTE_NOMBRE ?? "CLIENTE VARIOS", 70), L, y, fB); y += 13;
        Txt($"Documento: {(string.IsNullOrWhiteSpace(d.CLIENTE_DOC_NUMERO) ? "-" : d.CLIENTE_DOC_NUMERO)}", L, y, fN); y += 13;
        if (d.COD_COMPROBANTE_PAGO_SUNAT is 7 or 8) { Txt($"Corrige: {d.ORIGEN_NUM_COMPROBANTE} · Motivo {d.COD_TIPO_NOTA}: {Cortar(d.DES_SUSTENTO_NOTA ?? "", 80)}", L, y, fN); y += 13; }
        y += 6;
        // lineas
        g.DrawRectangle(XBrushes.LightGray, new XRect(L, y, R - L, 14));
        Txt("Cant.", L + 3, y + 2, fB); Txt("Descripcion", L + 55, y + 2, fB); TxtD("V. unit.", R - 125, y + 2, fB); TxtD("Desc.", R - 70, y + 2, fB); TxtD("Importe", R - 3, y + 2, fB); y += 17;
        // boleta POR CONSUMO: una sola linea con el total de las lineas en vez del detalle
        var lineasImpresas = d.FLG_POR_CONSUMO && d.Lineas.Count > 0
            ? new List<LineaComprobanteUbl> { new() { NUM_SECUENCIA = 1, DES_PRODUCTO = "POR CONSUMO", CAN_PRODUCTO = 1, PRE_UNITARIO = d.Lineas.Sum(x => x.VAL_VENTA), VAL_DESCUENTO = 0, VAL_VENTA = d.Lineas.Sum(x => x.VAL_VENTA) } }
            : d.Lineas.OrderBy(x => x.NUM_SECUENCIA).ToList();
        foreach (var l in lineasImpresas)
        {
            Txt(l.CAN_PRODUCTO.ToString("0.##", Inv), L + 3, y, fN); Txt(Cortar(l.DES_PRODUCTO ?? "", 62), L + 55, y, fN);
            TxtD(l.PRE_UNITARIO.ToString("N2", Inv), R - 125, y, fN); TxtD(l.VAL_DESCUENTO.ToString("N2", Inv), R - 70, y, fN); TxtD(l.VAL_VENTA.ToString("N2", Inv), R - 3, y, fN);
            y += 12;
            if (y > page.Height.Point - 200) { page = doc.AddPage(); page.Size = PdfSharp.PageSize.A4; g = XGraphics.FromPdfPage(page); y = 40; }
        }
        y += 8; g.DrawLine(XPens.Black, L, y, R, y); y += 6;
        void Tot(string s, decimal v) { Txt(s, R - 190, y, fN); TxtD(v.ToString("N2", Inv), R - 3, y, fN); y += 12; }
        if (d.Calculos.Count > 0)
        {
            // TODOS los conceptos de FINANZAS.COMPROBANTES_PAGO_CALCULO (concepto, tasa y valor), no solo los gravados
            if (y > page.Height.Point - 60 - d.Calculos.Count * 12) { page = doc.AddPage(); page.Size = PdfSharp.PageSize.A4; g = XGraphics.FromPdfPage(page); y = 40; }
            g.DrawRectangle(XBrushes.LightGray, new XRect(R - 300, y - 2, 300, 14));
            Txt("Concepto", R - 297, y, fB); TxtD("Tasa", R - 60, y, fB); TxtD("Valor", R - 3, y, fB); y += 15;
            foreach (var c in d.Calculos)
            {
                var esTotal = string.Equals(c.COD_TIPO_VALOR_CALCULO, "IMTOT", StringComparison.OrdinalIgnoreCase);
                var f = esTotal ? fB : fN;
                Txt(Ajustar(c.DES_TIPO_VALOR_CALCULO, f, 215), R - 297, y, f);
                if (c.TAS_IMPUESTO is { } tasa) TxtD(tasa.ToString("0.##", Inv) + "%", R - 60, y, f);
                TxtD(c.VAL_CALCULO.ToString("N2", Inv), R - 3, y, f); y += 12;
            }
            y += 6;
        }
        else
        {
            if (t.Gravado > 0) Tot("Op. gravada", t.Gravado); if (t.Exonerado > 0) Tot("Op. exonerada", t.Exonerado); if (t.Inafecto > 0) Tot("Op. inafecta", t.Inafecto); if (t.Exportacion > 0) Tot("Exportacion", t.Exportacion);
            Tot("IGV", t.Igv); Txt("IMPORTE TOTAL " + d.COD_MONEDA, R - 190, y, fB); TxtD(t.Total.ToString("N2", Inv), R - 3, y, fB); y += 18;
        }
        var totalLetras = d.Calculos.FirstOrDefault(c => string.Equals(c.COD_TIPO_VALOR_CALCULO, "IMTOT", StringComparison.OrdinalIgnoreCase))?.VAL_CALCULO ?? t.Total;
        Txt(NumeroALetras.Monto(totalLetras, d.COD_MONEDA), L, y, fN); y += 14;
        if (d.COD_COMPROBANTE_PAGO_SUNAT is not (7 or 8))
        {
            var formas = d.Pagos.Count > 0 ? string.Join("  ·  ", d.Pagos.Select(p => $"{p.DES_FORMA_PAGO.Trim()} {p.VAL_IMPORTE.ToString("N2", Inv)}")) : (d.FEC_VENCIMIENTO is { } v && v.Date > d.FEC_COMPROBANTE_PAGO.Date ? $"Credito (vence {v:dd/MM/yyyy})" : "Por cobrar");
            Txt("Forma de pago: " + Cortar(formas, 110), L, y, fN);
        }
        y += 24;
        // QR + hash
        var qr = ReporteCodigos.Qr(TextoQr(d, t), out var err);
        if (qr is not null)
        {
            int n = qr.GetLength(0); double celda = 90.0 / n, qx = L, qy = y;
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) if (qr[i, j]) g.DrawRectangle(XBrushes.Black, new XRect(qx + j * celda, qy + i * celda, celda + 0.2, celda + 0.2));
        }
        Txt("Representacion impresa del comprobante electronico.", L + 105, y + 4, fC);
        if (!string.IsNullOrWhiteSpace(hash)) Txt("Hash: " + hash, L + 105, y + 16, fC);
        Txt("Consulte su comprobante en el portal de SUNAT con los datos del codigo QR.", L + 105, y + 28, fC);
        using var ms = new MemoryStream(); doc.Save(ms, false); return ms.ToArray();
    }
}
