using System.Globalization;
using System.Text;

namespace Caja
{
    /// <summary>
    /// Lista de países con el mismo formato que la web: "DOM - República Dominicana"
    /// (código ISO de 3 letras y nombre en español). El código va al pasaporte (PAS_CODIGO_PAIS)
    /// y el nombre a la nacionalidad.
    /// </summary>
    public static class Paises
    {
        private sealed record Pais(string Codigo3, string Codigo2, string Nombre)
        {
            public string Texto => $"{Codigo3} - {Nombre}";
        }

        private static List<Pais>? _paises;

        private static List<Pais> Todos()
        {
            if (_paises != null) return _paises;

            // RegionInfo.DisplayName usa el idioma de la interfaz: se fija en español.
            var espanol = new CultureInfo("es-ES");
            var anterior = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = espanol;
                _paises = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                    .Select(c => { try { return new RegionInfo(c.Name); } catch (ArgumentException) { return null; } })
                    .Where(r => r != null && r.ThreeLetterISORegionName.Length == 3 && r.ThreeLetterISORegionName.All(char.IsLetter))
                    .DistinctBy(r => r!.ThreeLetterISORegionName)
                    .Select(r => new Pais(r!.ThreeLetterISORegionName, r.TwoLetterISORegionName, r.DisplayName))
                    .OrderBy(p => p.Nombre, StringComparer.Create(espanol, true))
                    .ToList();
            }
            finally
            {
                CultureInfo.CurrentUICulture = anterior;
            }
            return _paises;
        }

        /// <summary>Textos para llenar una lista desplegable.</summary>
        public static string[] Lista() => Todos().Select(p => p.Texto).ToArray();

        /// <summary>
        /// Devuelve el país en el formato común, o null si el texto no corresponde a ninguno.
        /// Acepta el formato común, el código de 3 o 2 letras, o el nombre ("DOM - Dominicana" → "DOM - República Dominicana").
        /// </summary>
        public static string? Normalizar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            string limpio = texto.Trim();
            string codigo = limpio.Contains('-') ? limpio[..limpio.IndexOf('-')].Trim() : limpio;
            string nombre = limpio.Contains('-') ? limpio[(limpio.IndexOf('-') + 1)..].Trim() : limpio;

            var p = Todos().FirstOrDefault(x => string.Equals(x.Texto, limpio, StringComparison.OrdinalIgnoreCase))
                 ?? Todos().FirstOrDefault(x => string.Equals(x.Codigo3, codigo, StringComparison.OrdinalIgnoreCase))
                 ?? Todos().FirstOrDefault(x => codigo.Length == 2 && string.Equals(x.Codigo2, codigo, StringComparison.OrdinalIgnoreCase))
                 ?? Todos().FirstOrDefault(x => SinTildes(x.Nombre) == SinTildes(nombre));
            return p?.Texto;
        }

        /// <summary>Separa "DOM - República Dominicana" en código (máx. 10 caracteres) y nombre.</summary>
        public static (string Codigo, string Nombre) Separar(string? texto)
        {
            string limpio = Normalizar(texto) ?? (texto ?? "").Trim();
            int guion = limpio.IndexOf('-');
            string codigo = (guion >= 0 ? limpio[..guion] : limpio).Trim();
            string nombre = (guion >= 0 ? limpio[(guion + 1)..] : limpio).Trim();
            if (codigo.Length > 10) codigo = codigo[..10];
            return (codigo, nombre);
        }

        private static string SinTildes(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s.Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(char.ToLowerInvariant(c));
            return sb.ToString().Trim();
        }
    }
}
