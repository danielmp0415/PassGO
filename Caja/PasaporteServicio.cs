using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Caja
{
    /// <summary>
    /// Reglas de pasaportes que comparten las pantallas de la Caja: estados, renovaciones y
    /// pasaportes anteriores de una persona.
    /// </summary>
    public static class PasaporteServicio
    {
        public const string UrlApi = "https://localhost:7004/";

        public const string PorImprimir = "Por imprimir";
        public const string Renovado = "Renovado";     // emitido desde la renovación web, también falta imprimirlo
        public const string Impreso = "Impreso";
        public const string Entregado = "Entregado";
        public const string Anulado = "Anulado";

        public static HttpClient CrearCliente() => new() { BaseAddress = new Uri(UrlApi), Timeout = TimeSpan.FromMinutes(2) };

        /// <summary>"Primera vez" (o "NA" de la web) es un primer pasaporte; cualquier otro motivo es una renovación.</summary>
        public static bool EsRenovacion(string? motivo) =>
            !string.IsNullOrWhiteSpace(motivo) &&
            !motivo.Trim().Equals("NA", StringComparison.OrdinalIgnoreCase) &&
            !motivo.Trim().Equals("Primera vez", StringComparison.OrdinalIgnoreCase);

        public static bool EstaEn(JObject pasaporte, params string[] estados) =>
            estados.Any(e => string.Equals((string?)pasaporte["pasEstado"], e, StringComparison.OrdinalIgnoreCase));

        public static bool FaltaImprimir(JObject pasaporte) =>
            EstaEn(pasaporte, PorImprimir, Renovado) || string.IsNullOrWhiteSpace((string?)pasaporte["pasEstado"]);

        public static DateTime? Fecha(JToken? valor)
        {
            if (valor == null || valor.Type == JTokenType.Null) return null;
            if (valor.Type == JTokenType.Date) return (DateTime)valor;
            return DateTime.TryParse(valor.ToString(), out var d) ? d : null;
        }

        public static async Task<JObject?> ObtenerAsync(HttpClient client, string recurso)
        {
            var r = await client.GetAsync(recurso);
            if (!r.IsSuccessStatusCode) return null;
            return JObject.Parse(await r.Content.ReadAsStringAsync());
        }

        /// <summary>
        /// Pasaportes no anulados de una persona. Un tutor y sus hijos comparten la cuenta, así que
        /// además del usuario se compara la solicitud de cada pasaporte: misma fecha de nacimiento y
        /// mismo nombre o mismo apellido (un cambio de datos puede cambiar uno de los dos).
        /// </summary>
        public static async Task<List<JObject>> PasaportesDeLaPersonaAsync(HttpClient client, int usuNum,
            string nombre, string apellido, DateTime nacimiento, int? excluirSolicitud = null)
        {
            var r = await client.GetAsync("api/Pasaporte");
            r.EnsureSuccessStatusCode();
            var delUsuario = JArray.Parse(await r.Content.ReadAsStringAsync()).OfType<JObject>()
                .Where(p => (int?)p["usuNum"] == usuNum && !EstaEn(p, Anulado))
                .Where(p => (int?)p["solNumero"] != null && (int?)p["solNumero"] != excluirSolicitud)
                .ToList();

            var resultado = new List<JObject>();
            foreach (var p in delUsuario)
            {
                var sol = await ObtenerAsync(client, $"api/Solicitud/{(int)p["solNumero"]!}");
                if (sol == null || Fecha(sol["solFechaNacimiento"])?.Date != nacimiento.Date) continue;
                if (Igual((string?)sol["solNombre"], nombre) || Igual((string?)sol["solApellido"], apellido))
                    resultado.Add(p);
            }
            return resultado;
        }

        /// <summary>
        /// Comprueba que el motivo concuerde con los pasaportes que ya tiene la persona.
        /// Devuelve el mensaje para el cajero, o null si todo está bien.
        /// </summary>
        public static async Task<string?> ValidarMotivoAsync(int usuNum, string nombre, string apellido,
            DateTime nacimiento, string? motivo)
        {
            List<JObject> previos;
            try
            {
                using var client = CrearCliente();
                previos = await PasaportesDeLaPersonaAsync(client, usuNum, nombre, apellido, nacimiento);
            }
            catch (Exception ex)
            {
                return "No se pudieron consultar los pasaportes anteriores: " + ex.Message;
            }

            string persona = $"{nombre} {apellido}".Trim();
            if (EsRenovacion(motivo) && previos.Count == 0)
                return $"{persona} no tiene pasaportes anteriores, así que no hay nada que renovar.\n" +
                       "Si es su primer pasaporte, elija el motivo «Primera vez».";

            if (!EsRenovacion(motivo) && previos.Count > 0)
            {
                var ultimo = previos.OrderByDescending(p => Fecha(p["pasFechaExpedicion"])).First();
                return $"{persona} ya tiene el pasaporte {ultimo["pasNumero"]} ({ultimo["pasEstado"]}, " +
                       $"vence el {Fecha(ultimo["pasFechaExpiracion"]):dd/MM/yyyy}).\n" +
                       "Elija el motivo de la renovación: Expiracion, Perdida, Deterioro, Agotamiento o Cambio Datos.";
            }
            return null;
        }

        public static async Task<bool> CambiarEstadoAsync(HttpClient client, JObject pasaporte, string estado)
        {
            pasaporte["pasEstado"] = estado;
            var contenido = new StringContent(JsonConvert.SerializeObject(pasaporte), Encoding.UTF8, "application/json");
            var r = await client.PutAsync($"api/Pasaporte/{(int)pasaporte["pasNumero"]!}", contenido);
            return r.IsSuccessStatusCode;
        }

        /// <summary>
        /// Al aprobar una renovación, los pasaportes anteriores de la persona dejan de valer.
        /// Devuelve los números anulados.
        /// </summary>
        public static async Task<List<int>> AnularAnterioresAsync(HttpClient client, int usuNum,
            string nombre, string apellido, DateTime nacimiento, int solicitudNueva)
        {
            var anulados = new List<int>();
            foreach (var p in await PasaportesDeLaPersonaAsync(client, usuNum, nombre, apellido, nacimiento, solicitudNueva))
                if (await CambiarEstadoAsync(client, p, Anulado))
                    anulados.Add((int)p["pasNumero"]!);
            return anulados;
        }

        private static bool Igual(string? a, string? b) =>
            !string.IsNullOrWhiteSpace(a) && string.Equals(a.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
