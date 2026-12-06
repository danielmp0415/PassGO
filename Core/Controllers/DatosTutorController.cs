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
using log4net;

namespace Core.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatosTutorController : ControllerBase
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(DatosTutorController));
        private readonly CoreDbContext _context;

        public DatosTutorController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: api/DatosTutor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DatosTutor>>> GetDatosTutors()
        {
            _logger.Info("Listando Datos de Tutores");
            return await _context.DatosTutors.ToListAsync();
        }

        // GET: api/DatosTutor/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DatosTutor>> GetDatosTutor(int id)
        {
            var datosTutor = await _context.DatosTutors.FindAsync(id);

            if (datosTutor == null)
            {
                _logger.Info($"El tutor con id {id} no existe");
                return NotFound();
            }

            return datosTutor;
        }

        // PUT: api/DatosTutor/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDatosTutor(int id, DatosTutorUpdateDto dto)
        {
            if (id != dto.TutNumero)
            {
                _logger.Info($"El id {id} no coincide con el id del tutor a actualizar {dto.TutNumero}");
                return BadRequest();
            }

            var datosTutor = new DatosTutor()
            {
                SolNumero = dto.SolNumero,
                TutNombre = dto.TutNombre,
                TutApellido = dto.TutApellido,
                TutDireccion = dto.TutDireccion,
                TutFechaNacimiento = dto.TutFechaNacimiento,
                TutPaisNacimiento = dto.TutPaisNacimiento,
                TutCartaAutorizacion = dto.TutCartaAutorizacion
            };

            _context.Entry(datosTutor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DatosTutorExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            _logger.Info($"El tutor con id {id} ha sido actualizado");
            return NoContent();
        }

        // POST: api/DatosTutor
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DatosTutor>> PostDatosTutor(DatosTutorCreateDto dto)
        {
            var datosTutor = new DatosTutor()
            {
                TutNombre = dto.TutNombre,
                SolNumero = dto.SolNumero,
                TutApellido = dto.TutApellido,
                TutDireccion = dto.TutDireccion,
                TutFechaNacimiento = dto.TutFechaNacimiento,
                TutPaisNacimiento = dto.TutPaisNacimiento,
                TutCartaAutorizacion = dto.TutCartaAutorizacion
            };
            _context.DatosTutors.Add(datosTutor);
            await _context.SaveChangesAsync();
            _logger.Info($"El tutor con id {datosTutor.TutNumero} ha sido creado");
            return CreatedAtAction("GetDatosTutor", new { id = datosTutor.TutNumero }, datosTutor);
        }

        // DELETE: api/DatosTutor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDatosTutor(int id)
        {
            var datosTutor = await _context.DatosTutors.FindAsync(id);
            if (datosTutor == null)
            {
                _logger.Info($"El tutor con id {id} no existe");
                return NotFound();
            }

            _context.DatosTutors.Remove(datosTutor);
            await _context.SaveChangesAsync();
            _logger.Info($"El tutor con id {id} ha sido eliminado");
            return NoContent();
        }

        private bool DatosTutorExists(int id)
        {
            return _context.DatosTutors.Any(e => e.TutNumero == id);
        }
    }
}
