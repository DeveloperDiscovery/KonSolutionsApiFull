using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using System.Xml.XPath;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.Application.Services.Ubl;

/// <summary>Cliente del servicio web SOAP de comprobantes (billService) de SUNAT, o de un OSE que lo expone igual: sendBill (factura y notas), sendSummary (resumen diario y baja) y getStatus (ticket).
/// Autenticacion WS-Security UsernameToken (RUC + usuario SOL, clave SOL). Las respuestas se clasifican: aceptado, rechazado (codigos 2000-3999 o CDR con codigo distinto de 0) o error tecnico (reintentable).</summary>
public class SunatSoapCliente
{
    private static readonly XNamespace Soap = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace Ser = "http://service.sunat.gob.pe";
    private static readonly XNamespace Wsse = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";
    private readonly HttpClient _http;
    private readonly string _url, _usuario, _clave;

    public const string UrlBeta = "https://e-beta.sunat.gob.pe/ol-ti-itcpfegem-beta/billService";
    public const string UrlProduccion = "https://e-factura.sunat.gob.pe/ol-ti-itcpfegem/billService";

    /// <param name="usuario">RUC + usuario SOL pegados (por ejemplo 20999999991MODDATOS).</param>
    public SunatSoapCliente(HttpClient http, string url, string usuario, string clave) { _http = http; _url = url; _usuario = usuario; _clave = clave; }

    public static byte[] Comprimir(string nombreXml, string xml)
    {
        using var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            var e = z.CreateEntry(nombreXml, CompressionLevel.Optimal);
            using var s = e.Open(); var b = new UTF8Encoding(false).GetBytes(xml); s.Write(b, 0, b.Length);
        }
        return ms.ToArray();
    }

    public async Task<SunatRespuesta> SendBillAsync(string nombreZip, byte[] zip, CancellationToken ct = default)
    {
        var r = await LlamarAsync(new XElement(Ser + "sendBill", new XElement("fileName", nombreZip), new XElement("contentFile", Convert.ToBase64String(zip))), ct);
        if (r.Resultado != "ERR" || r.Codigo is not null) return r;
        return r;
    }

    public async Task<SunatRespuesta> SendSummaryAsync(string nombreZip, byte[] zip, CancellationToken ct = default)
        => await LlamarAsync(new XElement(Ser + "sendSummary", new XElement("fileName", nombreZip), new XElement("contentFile", Convert.ToBase64String(zip))), ct);

    public async Task<SunatRespuesta> GetStatusAsync(string ticket, CancellationToken ct = default)
        => await LlamarAsync(new XElement(Ser + "getStatus", new XElement("ticket", ticket)), ct);

    private async Task<SunatRespuesta> LlamarAsync(XElement cuerpo, CancellationToken ct)
    {
        var sobre = new XDocument(new XElement(Soap + "Envelope", new XAttribute(XNamespace.Xmlns + "soapenv", Soap), new XAttribute(XNamespace.Xmlns + "ser", Ser), new XAttribute(XNamespace.Xmlns + "wsse", Wsse),
            new XElement(Soap + "Header", new XElement(Wsse + "Security", new XElement(Wsse + "UsernameToken", new XElement(Wsse + "Username", _usuario), new XElement(Wsse + "Password", _clave)))),
            new XElement(Soap + "Body", cuerpo)));
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, _url) { Content = new StringContent(sobre.ToString(SaveOptions.DisableFormatting), Encoding.UTF8, "text/xml") };
            req.Headers.Add("SOAPAction", "");
            using var resp = await _http.SendAsync(req, ct);
            var texto = await resp.Content.ReadAsStringAsync(ct);
            return Interpretar(texto, (int)resp.StatusCode);
        }
        catch (TaskCanceledException) { return new SunatRespuesta { Resultado = "ERR", Codigo = "TIMEOUT", Descripcion = "SUNAT no respondio a tiempo." }; }
        catch (HttpRequestException ex) { return new SunatRespuesta { Resultado = "ERR", Codigo = "RED", Descripcion = "No se pudo conectar con SUNAT: " + ex.Message }; }
    }

    /// <summary>Interpreta la respuesta SOAP (separado para poder probarlo sin red).</summary>
    public static SunatRespuesta Interpretar(string texto, int http = 200)
    {
        XDocument x;
        try { x = XDocument.Parse(texto); }
        catch { return new SunatRespuesta { Resultado = "ERR", Codigo = "HTTP" + http, Descripcion = "Respuesta no valida de SUNAT (HTTP " + http + ")." }; }
        var fault = x.Descendants().FirstOrDefault(e => e.Name.LocalName == "Fault");
        if (fault is not null)
        {
            var fc = fault.Descendants().FirstOrDefault(e => e.Name.LocalName == "faultcode")?.Value ?? "";
            var fs = fault.Descendants().FirstOrDefault(e => e.Name.LocalName == "faultstring")?.Value ?? "";
            var cod = new string(fc.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());
            return new SunatRespuesta { Resultado = Clasificar(cod), Codigo = string.IsNullOrEmpty(cod) ? fc : cod, Descripcion = fs };
        }
        string? Val(string n) => x.Descendants().FirstOrDefault(e => e.Name.LocalName == n)?.Value;
        var ticket = Val("ticket");
        var estado = Val("statusCode");
        var cdrB64 = Val("applicationResponse") ?? Val("content");
        byte[]? zip = null;
        if (!string.IsNullOrWhiteSpace(cdrB64)) { try { zip = Convert.FromBase64String(cdrB64.Trim()); } catch (FormatException) { /* el CDR no viene en base64: se trata como ausente */ } }
        if (estado == "98") return new SunatRespuesta { Resultado = "PRO", Codigo = "98", Descripcion = "SUNAT aun esta procesando el lote.", Ticket = ticket };
        if (ticket is not null && zip is null && estado is null) return new SunatRespuesta { Resultado = "ENV", Ticket = ticket, Descripcion = "Ticket recibido." };
        if (zip is null) return new SunatRespuesta { Resultado = estado == "99" ? "REC" : "ERR", Codigo = estado, Descripcion = estado == "99" ? "SUNAT proceso el lote con errores." : "La respuesta de SUNAT no trae el CDR." };
        var cdr = LeerCdr(zip);
        return new SunatRespuesta { Resultado = cdr.Aceptado ? "ACE" : "REC", Codigo = cdr.Codigo, Descripcion = cdr.Descripcion, CdrZip = zip, Ticket = ticket };
    }

    /// <summary>0 = aceptado; 2000-3999 rechazo; el resto (autenticacion, servicio no disponible...) es error tecnico y se puede reintentar.</summary>
    public static string Clasificar(string codigo) => int.TryParse(codigo, out var n) ? (n == 0 ? "ACE" : n is >= 2000 and <= 3999 ? "REC" : "ERR") : "ERR";

    /// <summary>Lee el CDR (zip con el ApplicationResponse): codigo, descripcion y si SUNAT lo acepto (ResponseCode 0).</summary>
    public static (bool Aceptado, string? Codigo, string? Descripcion) LeerCdr(byte[] zip)
    {
        try
        {
            using var z = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read);
            var e = z.Entries.FirstOrDefault(x => x.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
            if (e is null) return (false, null, "El CDR no trae el XML de respuesta.");
            using var s = e.Open(); var x = XDocument.Load(s);
            string? V(string n) => x.Descendants().FirstOrDefault(el => el.Name.LocalName == n)?.Value;
            var cod = V("ResponseCode"); var desc = V("Description");
            return (cod == "0", cod, desc);
        }
        catch { return (false, null, "El CDR no se pudo leer."); }
    }
}
