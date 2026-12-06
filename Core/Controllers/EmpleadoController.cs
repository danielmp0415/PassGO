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
    public class EmpleadoController : ControllerBase
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(EmpleadoController));
        private readonly CoreDbContext _context;

        public EmpleadoController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: api/Empleadoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
        {
            _logger.Info("Listando Empleados");
            return await _context.Empleados.ToListAsync();
        }

        // GET: api/Empleadoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Empleado>> GetEmpleado(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);

            if (empleado == null)
            {
                _logger.Info($"El empleado con id {id} no existe");
                return NotFound();
            }
            _logger.Info($"Retornando el empleado con id {id}");
            return empleado;
        }

        // PUT: api/Empleadoes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpleado(int id, EmpleadoUpdateDto dto)
        {
            if (id != dto.EmpNum)
            {
                _logger.Info($"El id {id} no coincide con el id del empleado a actualizar {dto.EmpNum}");
                return BadRequest();
            }

            var empleado = new Empleado()
            {
                EmpNum = dto.EmpNum,
                EmpNombre = dto.EmpNombre,
                EmpApellido = dto.EmpApellido,
                EmpUsuario = dto.EmpUsuario,
                EmpClave = dto.EmpClave,
                EmpCedula = dto.EmpCedula,
                EmpFechaIngreso = dto.EmpFechaIngreso,
                EmpSexo = dto.EmpSexo,
                EmpRol = dto.EmpRol
            };

            _context.Entry(empleado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpleadoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            _logger.Info($"Empleado con id {id} actualizado");
            return NoContent();
        }

        // POST: api/Empleadoes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Empleado>> PostEmpleado(EmpleadoCreateDto dto)
        {
            var empleado = new Empleado()
            {
                EmpNombre = dto.EmpNombre,
                EmpApellido = dto.EmpApellido,
                EmpUsuario = dto.EmpUsuario,
                EmpClave = dto.EmpClave,
                EmpCedula = dto.EmpCedula,
                EmpFechaIngreso = dto.EmpFechaIngreso,
                EmpSexo = dto.EmpSexo,
                EmpRol = dto.EmpRol
            };

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();
            _logger.Info($"Empleado con id {empleado.EmpNum} creado");
            return CreatedAtAction("GetEmpleado", new { id = empleado.EmpNum }, empleado);
        }

        // DELETE: api/Empleadoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                _logger.Info($"El empleado con id {id} no existe");
                return NotFound();
            }

            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();
            _logger.Info($"Empleado con id {id} eliminado");
            return NoContent();
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.EmpNum == id);
        }
    }
}
