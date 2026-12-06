using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Models;
using Core.DTOs.Create;
using Core.DTOs.Update;
using log4net;

namespace Core.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(UsuarioController));
        private readonly CoreDbContext _context;

        public UsuarioController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: api/Usuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            _logger.Info("Listando Usuarios");
            return await _context.Usuarios.ToListAsync();
        }

        // GET: api/Usuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios
            .Include(u => u.Pasaportes)
            .Include(u => u.Solicituds)
            .FirstOrDefaultAsync(u => u.UsuNum == id);

            if (usuario == null)
            {
                _logger.Info($"El usuario con id {id} no existe");
                return NotFound();
            }
            _logger.Info($"Retornando el usuario con id {id}");
            return usuario;
        }

        // PUT: api/Usuario/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, UsuarioUpdateDto dto)
        {
            if (id != dto.UsuNum)
            {
                _logger.Info($"El id {id} no coincide con el id del usuario a actualizar {dto.UsuNum}");
                return BadRequest();
            }

            var usuario = new Usuario()
            {
                UsuNum = dto.UsuNum,
                UsuNombre = dto.UsuNombre,
                UsuApellido = dto.UsuApellido,
                UsuCedula = dto.UsuCedula,
                UsuClave = dto.UsuClave,
                UsuSexo = dto.UsuSexo
            };

            _context.Entry(usuario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(id))
                {
                    _logger.Info($"El usuario con id {id} no existe");
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            _logger.Info($"El usuario con id {id} ha sido actualizado");
            return NoContent();
        }

        // POST: api/Usuario
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioCreateDto dto)
        {
            var usuario = new Usuario()
            {
                UsuNombre = dto.UsuNombre,
                UsuApellido = dto.UsuApellido,
                UsuCedula = dto.UsuCedula,
                UsuClave = dto.UsuClave,
                UsuSexo = dto.UsuSexo
            };
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            _logger.Info($"El usuario con id {usuario.UsuNum} ha sido creado");
            return CreatedAtAction("GetUsuario", new { id = usuario.UsuNum }, usuario);
        }

        // DELETE: api/Usuario/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            _logger.Info($"El usuario con id {id} ha sido eliminado");
            return NoContent();
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.UsuNum == id);
        }
    }
}
