using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_Marisol_Figueroa.Models;
using tl2_tp8_2025_Marisol_Figueroa.Repositorios;

namespace tl2_tp8_2025_Marisol_Figueroa.Controllers
{
    public class PresupuestosController : Controller
    {
        private PresupuestoRepository presupuestoRepository;

        public PresupuestosController()
        {
            presupuestoRepository = new PresupuestoRepository();
        }

        // GET: /Presupuestos
        [HttpGet]
        public IActionResult Index()
        {
            var presupuestos = presupuestoRepository.GetAll();
            return View(presupuestos);
        }

        // GET: /Presupuestos/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            var presupuesto = presupuestoRepository.ObtenerDetallesPorId(id);
            if (presupuesto == null)
                return NotFound();

            return View(presupuesto);
        }

        // GET: /Presupuestos/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Presupuestos/Create
        [HttpPost]
        public IActionResult Create(Presupuesto nuevo)
        {
            if (!ModelState.IsValid)
                return View(nuevo);

            nuevo.FechaCreacion = DateTime.Now;
            presupuestoRepository.CrearPresupuesto(nuevo);
            return RedirectToAction("Index");
        }

        // GET: /Presupuestos/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var presupuesto = presupuestoRepository.ObtenerDetallesPorId(id);
            if (presupuesto == null)
                return NotFound();

            return View(presupuesto);
        }

        // POST: /Presupuestos/Edit
        [HttpPost]
        public IActionResult Edit(Presupuesto presupuesto)
        {
            if (!ModelState.IsValid)
                return View(presupuesto);

            presupuestoRepository.EditarPresupuesto(presupuesto);
            return RedirectToAction("Index");
        }

        // GET: /Presupuestos/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var presupuesto = presupuestoRepository.ObtenerDetallesPorId(id);
            if (presupuesto == null)
                return NotFound();

            return View(presupuesto);
        }

        // POST: /Presupuestos/Delete
       [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirm(int id)
      {
        presupuestoRepository.Eliminar(id);
        return RedirectToAction("Index");
    }
    }
}
