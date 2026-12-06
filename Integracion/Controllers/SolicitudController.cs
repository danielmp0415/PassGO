using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Integracion.Models;
using Integracion.DTOs.Create;
using Integracion.DTOs.Update;
using Microsoft.EntityFrameworkCore;

namespace Integracion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IntegracionDbContext _context;

        public SolicitudController(IHttpClientFactory httpClientFactory, IntegracionDbContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        // GET: api/Solicitud
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicitudes()
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync("api/Solicitud");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var solicitudes = await response.Content.ReadFromJsonAsync<IEnumerable<Solicitud>>();
            return Ok(solicitudes);
        }

        // GET: api/Solicitud/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Solicitud>> GetSolicitud(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync($"api/Solicitud/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var solicitud = await response.Content.ReadFromJsonAsync<Solicitud>();
            return Ok(solicitud);
        }

        // POST: api/Solicitud
        [HttpPost]
        public async Task<ActionResult> PostSolicitud([FromBody] SolicitudCreateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PostAsJsonAsync("api/Solicitud", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var created = await response.Content.ReadFromJsonAsync<Solicitud>();

            // Guardar sin identity
            var solicitudLocal = new Solicitud
            {
                SolCedula = created.SolCedula,
                SolCorreo = created.SolCorreo,
                SolTelefono = created.SolTelefono,
                SolOficina = created.SolOficina,
                SolRazon = created.SolRazon,
                SolNombre = created.SolNombre,
                SolApellido = created.SolApellido,
                SolDireccion = created.SolDireccion,
                SolFechaNacimiento = created.SolFechaNacimiento,
                SolLugarNacimiento = created.SolLugarNacimiento,
                SolPaisNacimiento = created.SolPaisNacimiento,
                SolSexo = created.SolSexo,
                SolTipo = created.SolTipo,
                SolFoto = created.SolFoto,
                SolActaNac = created.SolActaNac,
                SolFotoCedula = created.SolFotoCedula,
                SolMotivoRenovacion = created.SolMotivoRenovacion,
                SolEstado = created.SolEstado,
                UsuNum = created.UsuNum,
                EmpNum = created.EmpNum
            };

            _context.Solicituds.Add(solicitudLocal);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSolicitud), new { id = created.SolNumero }, created);
        }

        // PUT: api/Solicitud/5
        [HttpPut("{id}")]
        public async Task<ActionResult> PutSolicitud(int id, [FromBody] SolicitudUpdateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PutAsJsonAsync($"api/Solicitud/{id}", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var solicitudLocal = await _context.Solicituds.FindAsync(id);
            if (solicitudLocal != null)
            {
                solicitudLocal.SolCedula = dto.SolCedula;
                solicitudLocal.SolCorreo = dto.SolCorreo;
                solicitudLocal.SolTelefono = dto.SolTelefono;
                solicitudLocal.SolOficina = dto.SolOficina;
                solicitudLocal.SolRazon = dto.SolRazon;
                solicitudLocal.SolNombre = dto.SolNombre;
                solicitudLocal.SolApellido = dto.SolApellido;
                solicitudLocal.SolDireccion = dto.SolDireccion;
                solicitudLocal.SolFechaNacimiento = dto.SolFechaNacimiento;
                solicitudLocal.SolLugarNacimiento = dto.SolLugarNacimiento;
                solicitudLocal.SolPaisNacimiento = dto.SolPaisNacimiento;
                solicitudLocal.SolSexo = dto.SolSexo;
                solicitudLocal.SolTipo = dto.SolTipo;
                solicitudLocal.SolFoto = dto.SolFoto;
                solicitudLocal.SolActaNac = dto.SolActaNac;
                solicitudLocal.SolFotoCedula = dto.SolFotoCedula;
                solicitudLocal.SolMotivoRenovacion = dto.SolMotivoRenovacion;
                solicitudLocal.SolEstado = dto.SolEstado;
                solicitudLocal.UsuNum = dto.UsuNum;
                solicitudLocal.EmpNum = dto.EmpNum;

                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // DELETE: api/Solicitud/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSolicitud(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.DeleteAsync($"api/Solicitud/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var solicitudLocal = await _context.Solicituds.FindAsync(id);
            if (solicitudLocal != null)
            {
                _context.Solicituds.Remove(solicitudLocal);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
