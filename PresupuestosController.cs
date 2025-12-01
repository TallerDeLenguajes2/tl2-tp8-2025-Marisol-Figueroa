using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ClaseMVC.Models;
using ClaseMVC.ViewModels.PresupuestoViewModels;
using ClaseMVC.ViewModels.AgregarProductoViewModel;

namespace ClaseMVC.Controllers;

    public class PresupuestosController : Controller
    {
        private readonly PresupuestoRepository _repo;
        private readonly ProductoRepository _productoRepo;
        private readonly ILogger<PresupuestosController> _logger;

        // ✔ Inyección de Dependencias 
        public PresupuestosController(
            ILogger<PresupuestosController> logger,
            PresupuestoRepository repo,
            ProductoRepository productoRepo)
        {
            _logger = logger;
            _repo = repo;
            _productoRepo = productoRepo;
        }

        // GET: Presupuestos/AgregarProducto
        public IActionResult AgregarProducto(int id)
        {
            var productos = _productoRepo.GetAll();

            var model = new AgregarProductoViewModels
            {
                IdPresupuesto = id,
                ListaProductos = new SelectList(productos, "IdProducto", "Descripcion")
            };

            return View(model);
        }

        // POST: Presupuestos/AgregarProducto
        [HttpPost]
        public IActionResult AgregarProducto(AgregarProductoViewModels model)
        {
            if (!ModelState.IsValid)
            {
                // Recargar combo si hubo error
                var productos = _productoRepo.GetAll();
                model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");

                return View(model);
            }

            _repo.AddDetalle(model.IdPresupuesto, model.IdProducto, model.Cantidad);

            return RedirectToAction(nameof(Details), new { id = model.IdPresupuesto });
        }

        // GET: Presupuestos/Details
        public IActionResult Details(int id)
        {
            var presupuesto = _repo.Get(id);

            if (presupuesto is null)
                return RedirectToAction("Index");

            return View(presupuesto);
        }

        // GET: Presupuestos/Index
        public IActionResult Index()
        {
            var presupuestos = _repo.GetAll();
            return View(presupuestos);
        }
    }

