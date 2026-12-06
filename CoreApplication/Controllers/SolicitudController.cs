using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CoreApplication.Models;
using System.Globalization;

namespace CoreApplication.Controllers
{
    public class SolicitudController : Controller
    {
        private readonly CoreDbContext _context;

        public SolicitudController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: Solicitud
        public async Task<IActionResult> Index()
        {
            var coreDbContext = _context.Solicituds.ToListAsync();

            return View(await coreDbContext);
        }

        // GET: Solicitud/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var solicitud = await _context.Solicituds
                .Include(s => s.EmpNumNavigation)
                .Include(s => s.UsuNumNavigation)
                .FirstOrDefaultAsync(m => m.SolNumero == id);
            if (solicitud == null)
            {
                return NotFound();
            }

            return View(solicitud);
        }

        // GET: Solicitud/Create
        public IActionResult Create()
        {
            var cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
            var countries = cultures
                .Select(culture => {
                    try
                    {
                        return new RegionInfo(culture.Name);
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(ri => ri != null)
                .GroupBy(ri => ri.TwoLetterISORegionName)
                .Select(g => g.First())
                .OrderBy(ri => ri.EnglishName)
                .Select(ri => new SelectListItem
                {
                    Value = ri.TwoLetterISORegionName,
                    Text = $"{ri.TwoLetterISORegionName} - {ri.EnglishName}" // Código separado por guion
                })
                .ToList();

            ViewBag.Paises = countries;

            ViewData["EmpNum"] = new SelectList(_context.Empleados, "EmpNum", "EmpNum");
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum");
            return View();
        }

        // POST: Solicitud/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SolNumero,SolCedula,SolCorreo,SolTelefono,SolOficina,SolRazon,SolNombre,SolApellido,SolDireccion,SolFechaNacimiento,SolLugarNacimiento,SolPaisNacimiento,SolSexo,SolTipo,SolMotivoRenovacion,SolEstado,UsuNum,EmpNum")] Solicitud solicitud,
            IFormFile SolFoto,
            IFormFile SolActaNac,
            IFormFile SolFotoCedula)
        {
            if (ModelState.IsValid)
            {
                solicitud.SolFoto = await ConvertFileToByteArray(SolFoto);
                solicitud.SolActaNac = await ConvertFileToByteArray(SolActaNac);
                solicitud.SolFotoCedula = await ConvertFileToByteArray(SolFotoCedula);

                _context.Add(solicitud);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmpNum"] = new SelectList(_context.Empleados, "EmpNum", "EmpNum", solicitud.EmpNum);
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum", solicitud.UsuNum);
            return View(solicitud);
        }


        // GET: Solicitud/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
            var countries = cultures
                .Select(culture => {
                    try
                    {
                        return new RegionInfo(culture.Name);
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(ri => ri != null)
                .GroupBy(ri => ri.TwoLetterISORegionName)
                .Select(g => g.First())
                .OrderBy(ri => ri.EnglishName)
                .Select(ri => new SelectListItem
                {
                    Value = ri.TwoLetterISORegionName,
                    Text = $"{ri.TwoLetterISORegionName} - {ri.EnglishName}" // Código separado por guion
                })
                .ToList();

            ViewBag.Paises = countries;

            if (id == null)
            {
                return NotFound();
            }

            var solicitud = await _context.Solicituds.FindAsync(id);
            if (solicitud == null)
            {
                return NotFound();
            }
            ViewData["EmpNum"] = new SelectList(_context.Empleados, "EmpNum", "EmpNum", solicitud.EmpNum);
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum", solicitud.UsuNum);
            return View(solicitud);
        }

        // POST: Solicitud/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SolNumero,SolCedula,SolCorreo,SolTelefono,SolOficina,SolRazon,SolNombre,SolApellido,SolDireccion,SolFechaNacimiento,SolLugarNacimiento,SolPaisNacimiento,SolSexo,SolTipo,SolFoto,SolActaNac,SolFotoCedula,SolMotivoRenovacion,SolEstado,UsuNum,EmpNum")] Solicitud solicitud, IFormFile SolFotoArchivo, IFormFile SolActaNacArchivo, IFormFile SolFotoCedulaArchivo)
        {
            if (id != solicitud.SolNumero)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Si se subió un nuevo archivo para SolFoto, actualizamos el campo SolFoto
                    if (SolFotoArchivo != null && SolFotoArchivo.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await SolFotoArchivo.CopyToAsync(memoryStream);
                            solicitud.SolFoto = memoryStream.ToArray();
                        }
                    }

                    // Si se subió un nuevo archivo para SolActaNac, actualizamos el campo SolActaNac
                    if (SolActaNacArchivo != null && SolActaNacArchivo.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await SolActaNacArchivo.CopyToAsync(memoryStream);
                            solicitud.SolActaNac = memoryStream.ToArray();
                        }
                    }

                    // Si se subió un nuevo archivo para SolFotoCedula, actualizamos el campo SolFotoCedula
                    if (SolFotoCedulaArchivo != null && SolFotoCedulaArchivo.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await SolFotoCedulaArchivo.CopyToAsync(memoryStream);
                            solicitud.SolFotoCedula = memoryStream.ToArray();
                        }
                    }

                    _context.Update(solicitud);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SolicitudExists(solicitud.SolNumero))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmpNum"] = new SelectList(_context.Empleados, "EmpNum", "EmpNum", solicitud.EmpNum);
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum", solicitud.UsuNum);
            return View(solicitud);
        }


        // GET: Solicitud/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var solicitud = await _context.Solicituds
                .Include(s => s.EmpNumNavigation)
                .Include(s => s.UsuNumNavigation)
                .FirstOrDefaultAsync(m => m.SolNumero == id);
            if (solicitud == null)
            {
                return NotFound();
            }

            return View(solicitud);
        }

        // POST: Solicitud/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var solicitud = await _context.Solicituds.FindAsync(id);
            if (solicitud != null)
            {
                _context.Solicituds.Remove(solicitud);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SolicitudExists(int id)
        {
            return _context.Solicituds.Any(e => e.SolNumero == id);
        }

        private async Task<byte[]> ConvertFileToByteArray(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }
        public IActionResult VerArchivo(int id, string campo)
        {
            var solicitud = _context.Solicituds.FirstOrDefault(s => s.SolNumero == id);
            if (solicitud == null) return NotFound();

            byte[] archivo = campo switch
            {
                "foto" => solicitud.SolFoto,
                "acta" => solicitud.SolActaNac,
                "cedula" => solicitud.SolFotoCedula,
                _ => null
            };

            if (archivo == null) return NotFound();

            return File(archivo, "application/octet-stream", $"{campo}_{id}.jpg");
        }


    }
}
