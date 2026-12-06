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
    public class DatosTutorController : ControllerBase
    {
        private readonly IntegracionDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public DatosTutorController(IntegracionDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // GET: api/DatosTutor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DatosTutor>>> GetDatosTutors()
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync("api/DatosTutor");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var tutores = await response.Content.ReadFromJsonAsync<IEnumerable<DatosTutor>>();
            return Ok(tutores);
        }

        // GET: api/DatosTutor/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DatosTutor>> GetDatosTutor(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync($"api/DatosTutor/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var tutor = await response.Content.ReadFromJsonAsync<DatosTutor>();
            return Ok(tutor);
        }

        // POST: api/DatosTutor
        [HttpPost]
        public async Task<ActionResult<DatosTutor>> PostDatosTutor(DatosTutorCreateDto dto)
        {
            var datosTutorCore = new DatosTutor()
            {
                SolNumero = dto.SolNumero,
                TutNombre = dto.TutNombre,
                TutApellido = dto.TutApellido,
                TutDireccion = dto.TutDireccion,
                TutFechaNacimiento = dto.TutFechaNacimiento,
                TutPaisNacimiento = dto.TutPaisNacimiento,
                TutCartaAutorizacion = dto.TutCartaAutorizacion
            };

            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PostAsJsonAsync("api/DatosTutor", dto);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
            }

            var datosTutorIntegracion = new DatosTutor()
            {
                SolNumero = datosTutorCore.SolNumero,
                TutNombre = datosTutorCore.TutNombre,
                TutApellido = datosTutorCore.TutApellido,
                TutDireccion = datosTutorCore.TutDireccion,
                TutFechaNacimiento = datosTutorCore.TutFechaNacimiento,
                TutPaisNacimiento = datosTutorCore.TutPaisNacimiento,
                TutCartaAutorizacion = datosTutorCore.TutCartaAutorizacion
            };

            _context.DatosTutors.Add(datosTutorIntegracion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDatosTutor", new { id = datosTutorIntegracion.TutNumero }, datosTutorIntegracion);
        }


        // PUT: api/DatosTutor/5
        [HttpPut("{id}")]
        public async Task<ActionResult> PutDatosTutor(int id, [FromBody] DatosTutorUpdateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PutAsJsonAsync($"api/DatosTutor/{id}", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var tutorLocal = await _context.DatosTutors.FindAsync(id);
            if (tutorLocal != null)
            {
                tutorLocal.SolNumero = dto.SolNumero;
                tutorLocal.TutNombre = dto.TutNombre;
                tutorLocal.TutApellido = dto.TutApellido;
                tutorLocal.TutDireccion = dto.TutDireccion;
                tutorLocal.TutFechaNacimiento = dto.TutFechaNacimiento;
                tutorLocal.TutPaisNacimiento = dto.TutPaisNacimiento;
                tutorLocal.TutCartaAutorizacion = dto.TutCartaAutorizacion;

                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // DELETE: api/DatosTutor/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDatosTutor(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.DeleteAsync($"api/DatosTutor/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var tutorLocal = await _context.DatosTutors.FindAsync(id);
            if (tutorLocal != null)
            {
                _context.DatosTutors.Remove(tutorLocal);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}