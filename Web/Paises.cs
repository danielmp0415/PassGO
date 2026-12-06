using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace Web
{
    /// <summary>
    /// Lista de países con el mismo formato que la Caja: "DOM - República Dominicana"
    /// (código ISO de 3 letras y nombre en español).
    /// </summary>
    public static class Paises
    {
        private class Pais
        {
            public string Codigo3;
            public string Codigo2;
            public string Nombre;
            public string Texto { get { return Codigo3 + " - " + Nombre; } }
        }

        private static readonly Lazy<List<Pais>> _paises = new Lazy<List<Pais>>(Cargar);

        private static List<Pais> Cargar()
        {
            var espanol = new CultureInfo("es-ES");
            var lista = new List<Pais>();
            var vistos = new HashSet<string>();
            foreach (var cultura in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
            {
                RegionInfo region;
                try { region = new RegionInfo(cultura.Name); }
                catch (ArgumentException) { continue; }

                string codigo = region.ThreeLetterISORegionName;
                if (codigo.Length != 3 || !codigo.All(char.IsLetter) || !vistos.Add(codigo)) continue;
                lista.Add(new Pais { Codigo3 = codigo, Codigo2 = region.TwoLetterISORegionName, Nombre = region.DisplayName });
            }
            return lista.OrderBy(p => p.Nombre, StringComparer.Create(espanol, true)).ToList();
        }

        /// <summary>Opciones para un &lt;datalist&gt;.</summary>
        public static string OpcionesHtml()
        {
            var sb = new StringBuilder();
            foreach (var p in _paises.Value)
                sb.Append("<option value=\"").Append(HttpUtility.HtmlAttributeEncode(p.Texto)).Append("\"></option>");
            return sb.ToString();
        }

        /// <summary>
        /// Devuelve el país en el formato común, o null si el texto no corresponde a ninguno.
        /// Acepta el formato común, el código de 3 o 2 letras, o el nombre ("DOM - Dominicana" → "DOM - República Dominicana").
        /// </summary>
        public static string Normalizar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            string limpio = texto.Trim();
            int guion = limpio.IndexOf('-');
            string codigo = guion >= 0 ? limpio.Substring(0, guion).Trim() : limpio;
            string nombre = guion >= 0 ? limpio.Substring(guion + 1).Trim() : limpio;
            var todos = _paises.Value;

            var p = todos.FirstOrDefault(x => string.Equals(x.Texto, limpio, StringComparison.OrdinalIgnoreCase))
                 ?? todos.FirstOrDefault(x => string.Equals(x.Codigo3, codigo, StringComparison.OrdinalIgnoreCase))
                 ?? todos.FirstOrDefault(x => codigo.Length == 2 && string.Equals(x.Codigo2, codigo, StringComparison.OrdinalIgnoreCase))
                 ?? todos.FirstOrDefault(x => SinTildes(x.Nombre) == SinTildes(nombre));
            return p == null ? null : p.Texto;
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
