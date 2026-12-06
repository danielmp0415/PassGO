using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Models;
using Core.DTOs.Update;
using Core.DTOs.Create;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using log4net;

namespace Core.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudController : ControllerBase
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(SolicitudController));
        private readonly CoreDbContext _context;

        public SolicitudController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: api/Solicituds
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Solicitud>>> GetSolicituds()
        {
            _logger.Info("Listando Solicitudes");
            return await _context.Solicituds.ToListAsync();
        }

        // GET: api/Solicituds/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Solicitud>> GetSolicitud(int id)
        {
            var solicitud = await _context.Solicituds.FindAsync(id);

            if (solicitud == null)
            {
                _logger.Info($"La solicitud con id {id} no existe");
                return NotFound();
            }
            _logger.Info($"Retornando la solicitud con id {id}");
            return solicitud;
        }

        // PUT: api/Solicituds/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSolicitud(int id, SolicitudUpdateDto dto)
        {
            if (id != dto.SolNumero)
            {
                _logger.Info($"El id {id} no coincide con el id de la solicitud a actualizar {dto.SolNumero}");
                return BadRequest();
            }
            var solicitud = new Solicitud()
            {
                SolNumero = dto.SolNumero,
                SolCedula = dto.SolCedula,
                SolCorreo = dto.SolCorreo,
                SolTelefono = dto.SolTelefono,
                SolOficina = dto.SolOficina,
                SolRazon = dto.SolRazon,
                SolNombre = dto.SolNombre,
                SolApellido = dto.SolApellido,
                SolDireccion = dto.SolDireccion,
                SolFechaNacimiento = dto.SolFechaNacimiento,
                SolLugarNacimiento = dto.SolLugarNacimiento,
                SolPaisNacimiento = dto.SolPaisNacimiento,
                SolSexo = dto.SolSexo,
                SolTipo = dto.SolTipo,
                SolFoto = dto.SolFoto,
                SolActaNac = dto.SolActaNac,
                SolFotoCedula = dto.SolFotoCedula,
                SolMotivoRenovacion = dto.SolMotivoRenovacion,
                SolEstado = dto.SolEstado,
                UsuNum = dto.UsuNum,
                EmpNum = dto.EmpNum
            };
            _context.Entry(solicitud).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SolicitudExists(id))
                {
                    _logger.Info($"La solicitud con id {id} no existe");
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            _logger.Info($"La solicitud con id {id} ha sido actualizada");
            return NoContent();
        }

        // POST: api/Solicituds
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Solicitud>> PostSolicitud(SolicitudCreateDto dto)
        {
            var solicitud = new Solicitud() { 
                SolCedula = dto.SolCedula,
                SolCorreo = dto.SolCorreo,
                SolTelefono = dto.SolTelefono,
                SolOficina = dto.SolOficina,
                SolRazon = dto.SolRazon,
                SolNombre  = dto.SolNombre,
                SolApellido = dto.SolApellido,
                SolDireccion = dto.SolDireccion,
                SolFechaNacimiento = dto.SolFechaNacimiento,
                SolLugarNacimiento = dto.SolLugarNacimiento,
                SolPaisNacimiento = dto.SolPaisNacimiento,
                SolSexo = dto.SolSexo,
                SolTipo = dto.SolTipo,
                SolFoto = dto.SolFoto,
                SolActaNac = dto.SolActaNac,
                SolFotoCedula = dto.SolFotoCedula,
                SolMotivoRenovacion = dto.SolMotivoRenovacion,
                SolEstado = dto.SolEstado,
                UsuNum = dto.UsuNum,
                EmpNum = dto.EmpNum
            };
            _context.Solicituds.Add(solicitud);
            await _context.SaveChangesAsync();
            _logger.Info($"La solicitud con id {solicitud.SolNumero} ha sido creada");
            return CreatedAtAction("GetSolicitud", new { id = solicitud.SolNumero }, solicitud);
        }

        // DELETE: api/Solicituds/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSolicitud(int id)
        {
            var solicitud = await _context.Solicituds.FindAsync(id);
            if (solicitud == null)
            {
                return NotFound();
            }

            _context.Solicituds.Remove(solicitud);
            await _context.SaveChangesAsync();
            _logger.Info($"La solicitud con id {id} ha sido eliminada");
            return NoContent();
        }

        private bool SolicitudExists(int id)
        {
            return _context.Solicituds.Any(e => e.SolNumero == id);
        }
    }
}
