using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Integracion.Models;
using Integracion.DTOs.Create;
using Integracion.DTOs.Update;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Integracion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasaporteController : ControllerBase
    {
        private readonly IntegracionDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public PasaporteController(IntegracionDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // GET: api/Pasaporte
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pasaporte>>> GetPasaportes()
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync("api/Pasaporte");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var pasaportes = await response.Content.ReadFromJsonAsync<IEnumerable<Pasaporte>>();
            return Ok(pasaportes);
        }

        // GET: api/Pasaporte/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pasaporte>> GetPasaporte(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync($"api/Pasaporte/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var pasaporte = await response.Content.ReadFromJsonAsync<Pasaporte>();
            return Ok(pasaporte);
        }

        // POST: api/Pasaporte
        [HttpPost]
        public async Task<ActionResult> PostPasaporte([FromBody] PasaporteCreateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PostAsJsonAsync("api/Pasaporte", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var creado = await response.Content.ReadFromJsonAsync<Pasaporte>();

            var pasaporteLocal = new Pasaporte
            {
                SolNumero = creado.SolNumero,
                UsuNum = creado.UsuNum,
                PasCodigoPais = creado.PasCodigoPais,
                PasNacionalidad = creado.PasNacionalidad,
                PasFechaExpedicion = creado.PasFechaExpedicion,
                PasFechaExpiracion = creado.PasFechaExpiracion,
                PasFirma = creado.PasFirma,
                PasEstado = creado.PasEstado
            };

            _context.Pasaportes.Add(pasaporteLocal);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPasaporte), new { id = creado.PasNumero }, creado);
        }

        // PUT: api/Pasaporte/5
        [HttpPut("{id}")]
        public async Task<ActionResult> PutPasaporte(int id, [FromBody] PasaporteUpdateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PutAsJsonAsync($"api/Pasaporte/{id}", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var pasaporteLocal = await _context.Pasaportes.FindAsync(id);
            if (pasaporteLocal != null)
            {
                pasaporteLocal.SolNumero = dto.SolNumero;
                pasaporteLocal.UsuNum = dto.UsuNum;
                pasaporteLocal.PasCodigoPais = dto.PasCodigoPais;
                pasaporteLocal.PasNacionalidad = dto.PasNacionalidad;
                pasaporteLocal.PasFechaExpedicion = dto.PasFechaExpedicion;
                pasaporteLocal.PasFechaExpiracion = dto.PasFechaExpiracion;
                pasaporteLocal.PasFirma = dto.PasFirma;
                pasaporteLocal.PasEstado = dto.PasEstado;

                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // DELETE: api/Pasaporte/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePasaporte(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.DeleteAsync($"api/Pasaporte/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var pasaporteLocal = await _context.Pasaportes.FindAsync(id);
            if (pasaporteLocal != null)
            {
                _context.Pasaportes.Remove(pasaporteLocal);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
