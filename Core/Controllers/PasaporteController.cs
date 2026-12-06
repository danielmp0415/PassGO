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
    public class PasaporteController : ControllerBase
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(PasaporteController));
        private readonly CoreDbContext _context;

        public PasaporteController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: api/Pasaporte
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pasaporte>>> GetPasaportes()
        {
            _logger.Info("Listando Pasaportes");
            return await _context.Pasaportes.ToListAsync();
        }

        // GET: api/Pasaporte/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pasaporte>> GetPasaporte(int id)
        {
            var pasaporte = await _context.Pasaportes.FindAsync(id);

            if (pasaporte == null)
            {
                _logger.Info($"El pasaporte con id {id} no existe");
                return NotFound();
            }
            _logger.Info($"Retonando el pasaporte con id {id}");
            return pasaporte;
        }

        // PUT: api/Pasaporte/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPasaporte(int id, PasaporteUpdateDto dto)
        {
            if (id != dto.PasNumero)
            {
                _logger.Info($"El id {id} no coincide con el id del pasaporte a actualizar {dto.PasNumero}");
                return BadRequest();
            }

            var pasaporte = new Pasaporte()
            {
                PasNumero = dto.PasNumero,
                SolNumero = dto.SolNumero,
                UsuNum = dto.UsuNum,
                PasCodigoPais = dto.PasCodigoPais,
                PasNacionalidad = dto.PasNacionalidad,
                PasFechaExpedicion = dto.PasFechaExpedicion,
                PasFechaExpiracion = dto.PasFechaExpiracion,
                PasFirma = dto.PasFirma,
                PasEstado = dto.PasEstado
            };

            _context.Entry(pasaporte).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PasaporteExists(id))
                {
                    _logger.Info($"El pasaporte con id {id} no existe");
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            _logger.Info($"Pasaporte con id {id} actualizado");
            return NoContent();
        }

        // POST: api/Pasaporte
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Pasaporte>> PostPasaporte(PasaporteCreateDto dto)
        {
            var pasaporte = new Pasaporte()
            {
                SolNumero = dto.SolNumero,
                UsuNum = dto.UsuNum,
                PasCodigoPais = dto.PasCodigoPais,
                PasNacionalidad = dto.PasNacionalidad,
                PasFechaExpedicion = dto.PasFechaExpedicion,
                PasFechaExpiracion = dto.PasFechaExpiracion,
                PasFirma = dto.PasFirma,
                PasEstado = dto.PasEstado
            };

            _context.Pasaportes.Add(pasaporte);
            await _context.SaveChangesAsync();
            _logger.Info($"Pasaporte con id {pasaporte.PasNumero} creado");
            return CreatedAtAction("GetPasaporte", new { id = pasaporte.PasNumero }, pasaporte);
        }

        // DELETE: api/Pasaporte/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePasaporte(int id)
        {
            var pasaporte = await _context.Pasaportes.FindAsync(id);
            if (pasaporte == null)
            {
                return NotFound();
            }

            _context.Pasaportes.Remove(pasaporte);
            await _context.SaveChangesAsync();
            _logger.Info($"Pasaporte con id {id} eliminado");
            return NoContent();
        }

        private bool PasaporteExists(int id)
        {
            return _context.Pasaportes.Any(e => e.PasNumero == id);
        }
    }
}
