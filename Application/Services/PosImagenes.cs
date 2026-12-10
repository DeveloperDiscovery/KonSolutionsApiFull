using System.Collections.Concurrent;

namespace KonSolutionsApi.Application.Services;

/// <summary>Imagen de un producto: archivo cuyo nombre es el CODIGO del producto, dentro de la carpeta configurada (Configuracion general > Imagenes de productos > Rutas de archivos).</summary>
public class PosImagen
{
    public byte[] Bytes { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = "application/octet-stream";
    public DateTime Modificado { get; set; }
}

public static class PosImagenes
{
    /// <summary>Extensiones admitidas, en orden de preferencia cuando un producto tiene mas de un archivo (webp, jpg, png...).</summary>
    public static readonly string[] Extensiones = { ".webp", ".jpg", ".jpeg", ".png", ".avif", ".bmp", ".gif" };

    static readonly ConcurrentDictionary<string, (DateTime Cuando, Dictionary<string, string> Indice)> _indices = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>El indice de la carpeta (codigo -> archivo) se guarda unos minutos: la carpeta puede ser una unidad de red y la carta pide muchas fotos.</summary>
    public static TimeSpan Vigencia { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>Solo letras, numeros, guion y guion bajo: el codigo nunca puede llevar rutas (..\, /, :) ni comodines.</summary>
    public static bool CodigoValido(string? codigo)
        => !string.IsNullOrWhiteSpace(codigo) && codigo.Length <= 40 && codigo.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');

    public static string TipoContenido(string extension) => extension.ToLowerInvariant() switch
    {
        ".webp" => "image/webp", ".jpg" or ".jpeg" => "image/jpeg", ".png" => "image/png", ".avif" => "image/avif", ".gif" => "image/gif", ".bmp" => "image/bmp", _ => "application/octet-stream"
    };

    private static Dictionary<string, string> Indice(string carpeta)
    {
        if (_indices.TryGetValue(carpeta, out var e) && DateTime.UtcNow - e.Cuando < Vigencia) return e.Indice;
        var idx = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Directory.EnumerateFiles(carpeta).Select(x => (Ruta: x, Ext: Path.GetExtension(x))).Where(x => Extensiones.Contains(x.Ext, StringComparer.OrdinalIgnoreCase))
                     .OrderBy(x => Array.FindIndex(Extensiones, y => string.Equals(y, x.Ext, StringComparison.OrdinalIgnoreCase))))
            idx.TryAdd(Path.GetFileNameWithoutExtension(f.Ruta), f.Ruta);           // el primero (por preferencia de extension) gana
        _indices[carpeta] = (DateTime.UtcNow, idx);
        return idx;
    }

    public static void Olvidar() => _indices.Clear();

    /// <summary>La imagen del producto en la carpeta, o null (codigo invalido, carpeta inexistente, sin archivo).</summary>
    public static async Task<PosImagen?> BuscarAsync(string? carpeta, string? codigo)
    {
        if (string.IsNullOrWhiteSpace(carpeta) || !CodigoValido(codigo) || !Directory.Exists(carpeta)) return null;
        if (!Indice(carpeta).TryGetValue(codigo!, out var ruta) || !File.Exists(ruta)) return null;
        return new PosImagen { Bytes = await File.ReadAllBytesAsync(ruta), ContentType = TipoContenido(Path.GetExtension(ruta)), Modificado = File.GetLastWriteTimeUtc(ruta) };
    }
}
