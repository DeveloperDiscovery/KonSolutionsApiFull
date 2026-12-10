namespace KonSolutionsApi.Application.Services.Ubl;

/// <summary>Monto en letras para la leyenda 1000 del comprobante: "SON CIENTO VEINTITRES CON 45/100 SOLES".</summary>
public static class NumeroALetras
{
    private static readonly string[] Unidades = { "", "UN", "DOS", "TRES", "CUATRO", "CINCO", "SEIS", "SIETE", "OCHO", "NUEVE", "DIEZ", "ONCE", "DOCE", "TRECE", "CATORCE", "QUINCE",
        "DIECISEIS", "DIECISIETE", "DIECIOCHO", "DIECINUEVE", "VEINTE", "VEINTIUN", "VEINTIDOS", "VEINTITRES", "VEINTICUATRO", "VEINTICINCO", "VEINTISEIS", "VEINTISIETE", "VEINTIOCHO", "VEINTINUEVE" };
    private static readonly string[] Decenas = { "", "", "", "TREINTA", "CUARENTA", "CINCUENTA", "SESENTA", "SETENTA", "OCHENTA", "NOVENTA" };
    private static readonly string[] Centenas = { "", "CIENTO", "DOSCIENTOS", "TRESCIENTOS", "CUATROCIENTOS", "QUINIENTOS", "SEISCIENTOS", "SETECIENTOS", "OCHOCIENTOS", "NOVECIENTOS" };

    public static string Monto(decimal monto, string moneda)
    {
        var m = Math.Round(Math.Abs(monto), 2, MidpointRounding.AwayFromZero);
        var entero = (long)Math.Truncate(m);
        var centavos = (int)Math.Round((m - entero) * 100);
        var nombre = moneda.ToUpperInvariant() switch { "PEN" => "SOLES", "USD" => "DOLARES AMERICANOS", "EUR" => "EUROS", _ => moneda.ToUpperInvariant() };
        return $"SON {Cuerpo(entero, true)} CON {centavos:00}/100 {nombre}";
    }

    public static string Entero(long n) => Cuerpo(n, false);

    // apocope = el numero va delante de MIL / MILLONES (UN, VEINTIUN) y no al final (UNO, VEINTIUNO)
    private static string Cuerpo(long n, bool apocope)
    {
        if (n == 0) return "CERO";
        if (n < 0) return "MENOS " + Cuerpo(-n, apocope);
        var partes = new List<string>();
        if (n >= 1_000_000)
        {
            var millones = n / 1_000_000;
            partes.Add(millones == 1 ? "UN MILLON" : Cuerpo(millones, true) + " MILLONES");
            n %= 1_000_000;
        }
        if (n >= 1000)
        {
            var miles = n / 1000;
            partes.Add(miles == 1 ? "MIL" : Menor1000(miles, true) + " MIL");
            n %= 1000;
        }
        if (n > 0) partes.Add(Menor1000(n, apocope));
        return string.Join(" ", partes);
    }

    private static string Menor1000(long n, bool apocope)
    {
        if (n == 100) return "CIEN";
        var s = new List<string>();
        if (n >= 100) { s.Add(Centenas[n / 100]); n %= 100; }
        if (n > 0)
        {
            if (n < 30) s.Add(!apocope && n == 1 ? "UNO" : !apocope && n == 21 ? "VEINTIUNO" : Unidades[n]);
            else
            {
                var d = Decenas[n / 10]; var u = n % 10;
                s.Add(u == 0 ? d : d + " Y " + (u == 1 && !apocope ? "UNO" : Unidades[u]));
            }
        }
        return string.Join(" ", s);
    }
}
