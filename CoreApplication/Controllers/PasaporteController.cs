using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CoreApplication.Models;

namespace CoreApplication.Controllers
{
    public class PasaporteController : Controller
    {
        private readonly CoreDbContext _context;

        public PasaporteController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: Pasaporte
        public async Task<IActionResult> Index()
        {
            var coreDbContext = _context.Pasaportes.Include(p => p.SolNumeroNavigation).Include(p => p.UsuNumNavigation);
            return View(await coreDbContext.ToListAsync());
        }

        // GET: Pasaporte/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pasaporte = await _context.Pasaportes
                .Include(p => p.SolNumeroNavigation)
                .Include(p => p.UsuNumNavigation)
                .FirstOrDefaultAsync(m => m.PasNumero == id);
            if (pasaporte == null)
            {
                return NotFound();
            }

            return View(pasaporte);
        }

        // GET: Pasaporte/Create
        public IActionResult Create()
        {
            ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero");
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum");
            return View();
        }

        // POST: Pasaporte/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PasNumero,SolNumero,UsuNum,PasCodigoPais,PasNacionalidad,PasFechaExpedicion,PasFechaExpiracion,PasEstado")] Pasaporte pasaporte, IFormFile PasFirmaArchivo)
        {
            if (ModelState.IsValid)
            {
                if (PasFirmaArchivo != null && PasFirmaArchivo.Length > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        await PasFirmaArchivo.CopyToAsync(ms);
                        pasaporte.PasFirma = ms.ToArray();
                    }
                }

                _context.Add(pasaporte);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero", pasaporte.SolNumero);
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum", pasaporte.UsuNum);
            return View(pasaporte);
        }

        // GET: Pasaporte/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pasaporte = await _context.Pasaportes.FindAsync(id);
            if (pasaporte == null)
            {
                return NotFound();
            }
            ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero", pasaporte.SolNumero);
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum", pasaporte.UsuNum);
            return View(pasaporte);
        }

        // POST: Pasaporte/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PasNumero,SolNumero,UsuNum,PasNacionalidad,PasCodigoPais,PasFechaExpedicion,PasFechaExpiracion,PasFirma,PasEstado")] Pasaporte pasaporte, IFormFile FirmaFile)
        {
            if (id != pasaporte.PasNumero)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Si se ha subido un nuevo archivo de imagen, lo guardamos
                    if (FirmaFile != null && FirmaFile.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await FirmaFile.CopyToAsync(memoryStream);
                            pasaporte.PasFirma = memoryStream.ToArray(); // Guardar la nueva imagen
                        }
                    }
                    // Si no se ha seleccionado un archivo, se conserva el valor original de PasFirma
                    else
                    {
                        // Si ya existe una imagen, no se sobrescribe
                        if (pasaporte.PasFirma == null || pasaporte.PasFirma.Length == 0)
                        {
                            // No hacer nada, mantener el valor anterior
                        }
                    }

                    _context.Update(pasaporte);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PasaporteExists(pasaporte.PasNumero))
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

            // Si ModelState no es válido, se vuelve a mostrar la vista
            ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero", pasaporte.SolNumero);
            ViewData["UsuNum"] = new SelectList(_context.Usuarios, "UsuNum", "UsuNum", pasaporte.UsuNum);
            return View(pasaporte);
        }


        // GET: Pasaporte/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pasaporte = await _context.Pasaportes
                .Include(p => p.SolNumeroNavigation)
                .Include(p => p.UsuNumNavigation)
                .FirstOrDefaultAsync(m => m.PasNumero == id);
            if (pasaporte == null)
            {
                return NotFound();
            }

            return View(pasaporte);
        }

        // POST: Pasaporte/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pasaporte = await _context.Pasaportes.FindAsync(id);
            if (pasaporte != null)
            {
                _context.Pasaportes.Remove(pasaporte);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PasaporteExists(int id)
        {
            return _context.Pasaportes.Any(e => e.PasNumero == id);
        }

        public IActionResult DescargarFirma(int id)
        {
            var pasaporte = _context.Pasaportes.Find(id);
            if (pasaporte == null || pasaporte.PasFirma == null)
            {
                return NotFound();
            }
            return File(pasaporte.PasFirma, "image/jpeg", $"Firma_{pasaporte.PasNumero}.jpg");
        }

    }
}
