using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Integracion.Models;
using Integracion.DTOs.Create;
using Integracion.DTOs.Update;

namespace Integracion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IntegracionDbContext _context;

        public EmpleadoController(IHttpClientFactory httpClientFactory, IntegracionDbContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        // GET: api/Empleado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync("api/Empleado");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var empleados = await response.Content.ReadFromJsonAsync<IEnumerable<Empleado>>();
            return Ok(empleados);
        }

        // GET: api/Empleado/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Empleado>> GetEmpleado(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync($"api/Empleado/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var empleado = await response.Content.ReadFromJsonAsync<Empleado>();
            return Ok(empleado);
        }

        // POST: api/Empleado
        [HttpPost]
        public async Task<ActionResult> PostEmpleado([FromBody] EmpleadoCreateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PostAsJsonAsync("api/Empleado", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var created = await response.Content.ReadFromJsonAsync<Empleado>();

            // Guardar en IntegracionDB sin EmpNum para evitar conflicto con IDENTITY
            var nuevoEmpleado = new Empleado
            {
                EmpNombre = created.EmpNombre,
                EmpApellido = created.EmpApellido,
                EmpUsuario = created.EmpUsuario,
                EmpClave = created.EmpClave,
                EmpCedula = created.EmpCedula,
                EmpFechaIngreso = created.EmpFechaIngreso,
                EmpSexo = created.EmpSexo,
                EmpRol = created.EmpRol
            };

            _context.Empleados.Add(nuevoEmpleado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmpleado), new { id = created.EmpNum }, created);
        }

        // PUT: api/Empleado/5
        [HttpPut("{id}")]
        public async Task<ActionResult> PutEmpleado(int id, [FromBody] EmpleadoUpdateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PutAsJsonAsync($"api/Empleado/{id}", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            return NoContent();
        }

        // DELETE: api/Empleado/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEmpleado(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.DeleteAsync($"api/Empleado/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            return NoContent();
        }
    }
}
