using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.Linq;

namespace KonSolutionsApi.Application.Services.Ubl;

/// <summary>Firma el XML UBL con el certificado digital del emisor (XMLDSig envuelta, RSA-SHA256, C14N) y la deja en ext:UBLExtensions/ext:UBLExtension/ext:ExtensionContent, como pide SUNAT.</summary>
public static class FirmadorXml
{
    private static readonly XNamespace Ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";

    /// <summary>Devuelve el XML firmado y el DigestValue (base64), que es el hash del codigo QR.</summary>
    public static (string Xml, string Hash) Firmar(XDocument documento, byte[] pfx, string clave)
    {
        using var cert = X509CertificateLoader.LoadPkcs12(pfx, clave, X509KeyStorageFlags.EphemeralKeySet);
        using var rsa = cert.GetRSAPrivateKey() ?? throw new InvalidOperationException("El certificado no trae clave privada RSA: hace falta el .pfx completo para firmar.");
        var ahora = DateTime.UtcNow;
        if (ahora < cert.NotBefore.ToUniversalTime() || ahora > cert.NotAfter.ToUniversalTime()) throw new InvalidOperationException($"El certificado digital esta vencido o aun no es valido (vigencia {cert.NotBefore:yyyy-MM-dd} a {cert.NotAfter:yyyy-MM-dd}).");

        var xml = new XmlDocument { PreserveWhitespace = true };
        using (var r = documento.CreateReader()) xml.Load(r);
        var contenedor = xml.GetElementsByTagName("ExtensionContent", Ext.NamespaceName)[0] ?? throw new InvalidOperationException("El XML no tiene el contenedor de la firma (ext:ExtensionContent).");

        var firmado = new SignedXml(xml) { SigningKey = rsa };
        firmado.SignedInfo!.CanonicalizationMethod = SignedXml.XmlDsigC14NTransformUrl;
        firmado.SignedInfo.SignatureMethod = SignedXml.XmlDsigRSASHA256Url;
        var referencia = new Reference("") { DigestMethod = SignedXml.XmlDsigSHA256Url };
        referencia.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        firmado.AddReference(referencia);
        var info = new KeyInfo();
        info.AddClause(new KeyInfoX509Data(cert));
        firmado.KeyInfo = info;
        firmado.Signature.Id = UblComprobanteGenerador.IdFirma;
        firmado.ComputeSignature();

        var elemento = firmado.GetXml();
        contenedor.AppendChild(xml.ImportNode(elemento, true));
        var hash = Convert.ToBase64String(referencia.DigestValue!);

        if (xml.FirstChild is not XmlDeclaration) xml.InsertBefore(xml.CreateXmlDeclaration("1.0", "UTF-8", null), xml.DocumentElement);
        using var ms = new MemoryStream();
        using (var xw = XmlWriter.Create(ms, new XmlWriterSettings { Indent = false, Encoding = new System.Text.UTF8Encoding(false) })) xml.Save(xw);
        return (System.Text.Encoding.UTF8.GetString(ms.ToArray()), hash);
    }

    /// <summary>Verifica la firma de un XML ya firmado (para pruebas y para revisar lo guardado).</summary>
    public static bool Verificar(string xmlFirmado)
    {
        var xml = new XmlDocument { PreserveWhitespace = true };
        xml.LoadXml(xmlFirmado);
        var nodo = xml.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#");
        if (nodo.Count != 1) return false;
        var s = new SignedXml(xml);
        s.LoadXml((XmlElement)nodo[0]!);
        return s.CheckSignature();
    }
}
