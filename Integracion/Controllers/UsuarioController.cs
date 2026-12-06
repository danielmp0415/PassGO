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
    public class UsuarioController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IntegracionDbContext _context;

        public UsuarioController(IHttpClientFactory httpClientFactory, IntegracionDbContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        // GET: api/Usuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync("api/Usuario");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var usuarios = await response.Content.ReadFromJsonAsync<IEnumerable<Usuario>>();
            return Ok(usuarios);
        }

        // GET: api/Usuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.GetAsync($"api/Usuario/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var usuario = await response.Content.ReadFromJsonAsync<Usuario>();
            return Ok(usuario);
        }

        // POST: api/Usuario
        [HttpPost]
        public async Task<ActionResult> PostUsuario([FromBody] UsuarioCreateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PostAsJsonAsync("api/Usuario", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var created = await response.Content.ReadFromJsonAsync<Usuario>();

            // Crear objeto nuevo sin ID
            var usuarioLocal = new Usuario
            {
                UsuNombre = created.UsuNombre,
                UsuApellido = created.UsuApellido,
                UsuCedula = created.UsuCedula,
                UsuClave = created.UsuClave,
                UsuSexo = created.UsuSexo
            };

            _context.Usuarios.Add(usuarioLocal);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsuario), new { id = created.UsuNum }, created);
        }


        // PUT: api/Usuario/5
        [HttpPut("{id}")]
        public async Task<ActionResult> PutUsuario(int id, [FromBody] UsuarioUpdateDto dto)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.PutAsJsonAsync($"api/Usuario/{id}", dto);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var usuarioLocal = await _context.Usuarios.FindAsync(id);
            if (usuarioLocal != null)
            {
                usuarioLocal.UsuNombre = dto.UsuNombre;
                usuarioLocal.UsuApellido = dto.UsuApellido;
                usuarioLocal.UsuCedula = dto.UsuCedula;
                usuarioLocal.UsuClave = dto.UsuClave;
                usuarioLocal.UsuSexo = dto.UsuSexo;

                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // DELETE: api/Usuario/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUsuario(int id)
        {
            var client = _httpClientFactory.CreateClient("CoreAPI");
            var response = await client.DeleteAsync($"api/Usuario/{id}");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

            var usuarioLocal = await _context.Usuarios.FindAsync(id);
            if (usuarioLocal != null)
            {
                _context.Usuarios.Remove(usuarioLocal);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
