using System;
using System.Collections.Generic; // requerido para List<T>
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FormularioFactura.Models;

namespace FormularioFactura.Controllers
{
    // Ruta por atributo: /Facturas/{Accion}
    [Route("[controller]/[action]")]
    public class FacturasController : Controller
    {
        private readonly AppDbContext _context;

        public FacturasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Facturas
        public async Task<IActionResult> Index()
        {
            var facturas = await _context.Facturas
                .Include(f => f.Nit)
                .ToListAsync();
            return View(facturas);
        }

        // GET: Facturas/Create
        public IActionResult Create()
        {
            ViewBag.Nits = new SelectList(_context.Nit, "NitId", "NitNombre");
            ViewBag.Articulos = new SelectList(_context.Articulos, "Arti_Codigo", "Art_Nombre");
            return View();
        }

        // POST: Facturas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Factura factura)
        {
            if (ModelState.IsValid)
            {
                factura.Fecha = DateTime.Now;
                _context.Add(factura);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Factura guardada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Nits = new SelectList(_context.Nit, "NitId", "NitNombre", factura.NitId);
            ViewBag.Articulos = new SelectList(_context.Articulos, "Arti_Codigo", "Art_Nombre");
            return View(factura);
        }

        // ====== ENDPOINTS PARA EL FORMULARIO (stubs para probar UI) ======

        // GET /Facturas/BuscarClientes?filtro=...
        [HttpGet]
        public IActionResult BuscarClientes(string filtro = "")
        {
            var data = new[]
            {
                new { nitId = 1, nitDocumento = "900123456", nitNombre = "Cliente Demo 1", nitCupo = 500000m, nitPlazo = 30 },
                new { nitId = 2, nitDocumento = "800987654", nitNombre = "Cliente Demo 2", nitCupo = 300000m, nitPlazo = 15 }
            };
            return Json(data); // devuelve JSON para AJAX
        }

        // GET /Facturas/BuscarArticulos?filtro=...
        [HttpGet]
        public IActionResult BuscarArticulos(string filtro = "")
        {
            var data = new[]
            {
                new { arti_Codigo = "A001", art_Nombre = "Acetaminofén 500mg", art_Laboratorio = "Lab A", arti_Saldo = 120, arti_Costos = 800m, arti_PrecioVenta = 1200m },
                new { arti_Codigo = "A002", art_Nombre = "Ibuprofeno 400mg",   art_Laboratorio = "Lab B", arti_Saldo = 80,  arti_Costos = 900m, arti_PrecioVenta = 1350m }
            };
            return Json(data); // devuelve JSON para AJAX
        }

        // DTOs usados por el POST
        public class FacturaLineaDto
        {
            public string Codigo { get; set; }
            public string Naturaleza { get; set; }
            public int Unidades { get; set; }
            public decimal Costo { get; set; }
            public decimal Precio { get; set; }
        }

        public class FacturaDto
        {
            public string NumeroFactura { get; set; }
            public DateTime Fecha { get; set; }
            public string NitDocumento { get; set; }
            public List<FacturaLineaDto> Detalles { get; set; }
        }

        // POST /Facturas/GuardarFactura
        [HttpPost]
        public IActionResult GuardarFactura([FromBody] FacturaDto dto)
        {
            if (dto == null || dto.Detalles == null || dto.Detalles.Count < 3)
                return Json(new { success = false, message = "Factura inválida" });

            // Stub: confirma recepción para probar UI end-to-end
            return Json(new { success = true, message = "Factura recibida (stub)" });
        }
    }
}
