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
    public class DatosTutorController : Controller
    {
        private readonly CoreDbContext _context;

        public DatosTutorController(CoreDbContext context)
        {
            _context = context;
        }

        // GET: DatosTutor
        public async Task<IActionResult> Index()
        {
            var coreDbContext = _context.DatosTutors.Include(d => d.SolNumeroNavigation);
            return View(await coreDbContext.ToListAsync());
        }

        // GET: DatosTutor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var datosTutor = await _context.DatosTutors
                .Include(d => d.SolNumeroNavigation)
                .FirstOrDefaultAsync(m => m.TutNumero == id);
            if (datosTutor == null)
            {
                return NotFound();
            }

            return View(datosTutor);
        }

        // GET: DatosTutor/Create
        public IActionResult Create()
        {
            ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero");
            return View();
        }

        // POST: DatosTutor/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TutNumero,SolNumero,TutNombre,TutApellido,TutDireccion,TutFechaNacimiento,TutPaisNacimiento")] DatosTutor datosTutor, IFormFile? TutCartaAutorizacion)
        {
            if (!ModelState.IsValid)
            {
                if (TutCartaAutorizacion != null && TutCartaAutorizacion.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await TutCartaAutorizacion.CopyToAsync(memoryStream);
                        datosTutor.TutCartaAutorizacion = memoryStream.ToArray(); // Convert the file to byte[]
                    }
                }
                _context.Add(datosTutor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero", datosTutor.SolNumero);
            return View(datosTutor);
        }

        // GET: DatosTutor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var datosTutor = await _context.DatosTutors.FindAsync(id);
            if (datosTutor == null)
            {
                return NotFound();
            }
            ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero", datosTutor.SolNumero);
            return View(datosTutor);
        }

        // POST: DatosTutor/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TutNumero,SolNumero,TutNombre,TutApellido,TutDireccion,TutFechaNacimiento,TutPaisNacimiento")] DatosTutor datosTutor, IFormFile? nuevaCartaAutorizacion)
        {
            if (id != datosTutor.TutNumero)
                return NotFound();

            if (!ModelState.IsValid)
            {
                // No lances una excepción aquí, simplemente regresa la vista con el modelo
                ViewData["SolNumero"] = new SelectList(_context.Solicituds, "SolNumero", "SolNumero", datosTutor.SolNumero);
                return View(datosTutor);
            }

            var tutorExistente = await _context.DatosTutors.FindAsync(id);
            if (tutorExistente == null)
                return NotFound();

            // Actualiza los campos básicos
            tutorExistente.SolNumero = datosTutor.SolNumero;
            tutorExistente.TutNombre = datosTutor.TutNombre;
            tutorExistente.TutApellido = datosTutor.TutApellido;
            tutorExistente.TutDireccion = datosTutor.TutDireccion;
            tutorExistente.TutFechaNacimiento = datosTutor.TutFechaNacimiento;
            tutorExistente.TutPaisNacimiento = datosTutor.TutPaisNacimiento;

            // Si hay una nueva carta de autorización, actualízala
            if (nuevaCartaAutorizacion != null && nuevaCartaAutorizacion.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await nuevaCartaAutorizacion.CopyToAsync(memoryStream);
                    tutorExistente.TutCartaAutorizacion = memoryStream.ToArray();
                }
            }

            try
            {
                _context.Update(tutorExistente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DatosTutorExists(datosTutor.TutNumero))
                    return NotFound();
                else
                    throw;
            }
        }


        // GET: DatosTutor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var datosTutor = await _context.DatosTutors
                .Include(d => d.SolNumeroNavigation)
                .FirstOrDefaultAsync(m => m.TutNumero == id);
            if (datosTutor == null)
            {
                return NotFound();
            }

            return View(datosTutor);
        }

        // POST: DatosTutor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var datosTutor = await _context.DatosTutors.FindAsync(id);
            if (datosTutor != null)
            {
                _context.DatosTutors.Remove(datosTutor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DatosTutorExists(int id)
        {
            return _context.DatosTutors.Any(e => e.TutNumero == id);
        }
        public IActionResult DescargarCartaAutorizacion(int id)
        {
            var tutor = _context.DatosTutors.FirstOrDefault(t => t.TutNumero == id);
            if (tutor == null || tutor.TutCartaAutorizacion == null)
            {
                return NotFound();
            }

            var data = tutor.TutCartaAutorizacion;
            string contentType;
            string fileExtension;

            // Detectar tipo de archivo por "magic number"
            if (data.Length >= 4 && data[0] == 0x25 && data[1] == 0x50 && data[2] == 0x44 && data[3] == 0x46)
            {
                // PDF
                contentType = "application/pdf";
                fileExtension = "pdf";
            }
            else if (data[0] == 0xFF && data[1] == 0xD8)
            {
                // JPEG
                contentType = "image/jpeg";
                fileExtension = "jpg";
            }
            else if (data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
            {
                // PNG
                contentType = "image/png";
                fileExtension = "png";
            }
            else
            {
                // Desconocido
                contentType = "application/octet-stream";
                fileExtension = "bin";
            }

            var fileName = $"CartaAutorizacion_{id}.{fileExtension}";
            return File(data, contentType, fileName);
        }
    }
}
