using CoreApplication.Models;
using CoreApplication.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CoreApplication.Controllers
{
    public class HomeController : Controller
    {
        private static readonly string[] EstadosPorRevisar = { "Pendiente", "Enviada" };

        private readonly ILogger<HomeController> _logger;
        private readonly CoreDbContext _context;

        public HomeController(ILogger<HomeController> logger, CoreDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        /// <summary>Panel de inicio: cifras generales y últimas solicitudes.</summary>
        public async Task<IActionResult> Index()
        {
            // Solo se leen las columnas necesarias: las solicitudes guardan imágenes pesadas.
            var solicitudes = await _context.Solicituds.AsNoTracking()
                .Select(s => new { s.SolNumero, s.SolNombre, s.SolApellido, s.SolTipo, s.SolEstado, s.SolOficina })
                .ToListAsync();
            var pasaportes = await _context.Pasaportes.AsNoTracking()
                .Select(p => p.PasEstado)
                .ToListAsync();

            static List<Conteo> Agrupar(IEnumerable<string?> valores) => valores
                .GroupBy(v => string.IsNullOrWhiteSpace(v) ? "Sin dato" : v.Trim())
                .Select(g => new Conteo { Nombre = g.Key, Cantidad = g.Count() })
                .OrderByDescending(c => c.Cantidad).ThenBy(c => c.Nombre)
                .ToList();

            var modelo = new PanelViewModel
            {
                SolicitudesTotal = solicitudes.Count,
                SolicitudesPorRevisar = solicitudes.Count(s => EstadosPorRevisar.Contains(s.SolEstado)),
                SolicitudesAprobadas = solicitudes.Count(s => s.SolEstado == "Aprobada"),
                SolicitudesDenegadas = solicitudes.Count(s => s.SolEstado == "Denegada"),
                PasaportesTotal = pasaportes.Count,
                PasaportesEntregados = pasaportes.Count(e => e == "Entregado"),
                Usuarios = await _context.Usuarios.CountAsync(),
                Empleados = await _context.Empleados.CountAsync(),
                SolicitudesPorEstado = Agrupar(solicitudes.Select(s => s.SolEstado)),
                SolicitudesPorTipo = Agrupar(solicitudes.Select(s => s.SolTipo)),
                PasaportesPorEstado = Agrupar(pasaportes),
                Recientes = solicitudes
                    .OrderByDescending(s => EstadosPorRevisar.Contains(s.SolEstado))
                    .ThenByDescending(s => s.SolNumero)
                    .Take(6)
                    .Select(s => new SolicitudResumen
                    {
                        Numero = s.SolNumero,
                        Solicitante = $"{s.SolNombre} {s.SolApellido}".Trim(),
                        Tipo = s.SolTipo,
                        Estado = s.SolEstado,
                        Oficina = s.SolOficina
                    })
                    .ToList()
            };

            return View(modelo);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
