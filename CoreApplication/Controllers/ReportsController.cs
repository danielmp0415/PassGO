using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoreApplication.Models;
using CoreApplication.ViewModels;
using System;
using System.Linq;

namespace CoreApplication.Controllers
{
    public class ReportesController : Controller
    {
        private readonly CoreDbContext _context;
        public ReportesController(CoreDbContext context) => _context = context;

        public IActionResult Index() => View();

        // Pasaportes emitidos por rango de fechas
        public IActionResult PasaportesPorFecha(DateTime? desde, DateTime? hasta)
        {
            DateOnly? desdeDO = desde.HasValue ? DateOnly.FromDateTime(desde.Value) : null;
            DateOnly? hastaDO = hasta.HasValue ? DateOnly.FromDateTime(hasta.Value) : null;

            var data = _context.Pasaportes
                .Where(p => p.PasFechaExpedicion.HasValue
                    && (!desdeDO.HasValue || p.PasFechaExpedicion.Value >= desdeDO.Value)
                    && (!hastaDO.HasValue || p.PasFechaExpedicion.Value <= hastaDO.Value))
                .GroupBy(p => p.PasFechaExpedicion.Value)
                .Select(g => new PasaportesPorFechaViewModel
                {
                    Fecha = g.Key,
                    Cantidad = g.Count()
                })
                .OrderBy(x => x.Fecha)
                .ToList();

            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");
            return View(data);
        }

        // Pasaportes entregados vs pendientes
        public IActionResult EntregadosVsPendientes()
        {
            var total = _context.Pasaportes.Count();
            var entregados = _context.Pasaportes.Count(p => p.PasEstado == "Entregado");
            var pendientes = total - entregados;

            var data = new[] {
                new EntregadoPendienteViewModel { Estado = "Entregado", Cantidad = entregados },
                new EntregadoPendienteViewModel { Estado = "Pendiente", Cantidad = pendientes }
            };

            return View(data);
        }

        // Tendencia mensual de solicitudes
        public IActionResult TendenciaMensualSolicitudes()
        {
            var data = _context.Solicituds
            .Where(s => s.SolFechaNacimiento.HasValue)
            .AsEnumerable() // <-- Fuerza que lo demás se ejecute en memoria
            .GroupBy(s => new {
                Year = s.SolFechaNacimiento.Value.Year,
                Month = s.SolFechaNacimiento.Value.Month
            })
            .Select(g => new TendenciaMensualViewModel
            {
                Periodo = $"{g.Key.Year}-{g.Key.Month:00}",
                Cantidad = g.Count()
            })
            .OrderBy(x => x.Periodo)
            .ToList();


            return View(data);
        }
        public IActionResult RevenuePorTipo()
        {
            const decimal precioNormal = 1500m;
            const decimal precioExpress = 2000m;

            var data = _context.Solicituds
                .GroupBy(s => s.SolTipo)
                .Select(g => new RevenuePorTipoViewModel
                {
                    Tipo = g.Key,
                    Total = g.Key == "Express" ? g.Count() * precioExpress : g.Count() * precioNormal
                })
                .ToList();

            return View(data);
        }
    }
}