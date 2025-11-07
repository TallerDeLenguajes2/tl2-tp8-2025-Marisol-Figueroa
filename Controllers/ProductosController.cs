using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_Marisol_Figueroa.Models;
using tl2_tp8_2025_Marisol_Figueroa.Repositorios;

namespace tl2_tp8_2025_Marisol_Figueroa.Controllers
{
    public class ProductosController : Controller
    {
        private ProductoRepository productoRepository;

        public ProductosController()
        {
            productoRepository = new ProductoRepository();
        }

        // GET: /Productos
        [HttpGet]
        public IActionResult Index()
        {
            List<Producto> productos = productoRepository.GetAll();
            return View(productos);
        }

        // GET: /Productos/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            var producto = productoRepository.GetById(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // GET: /Productos/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Productos/Create
        [HttpPost]
        public IActionResult Create(Producto nuevo)
        {
            if (!ModelState.IsValid)
                return View(nuevo);

            productoRepository.Crear(nuevo);
            return RedirectToAction("Index");
        }

        // GET: /Productos/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var producto = productoRepository.GetById(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // POST: /Productos/Edit/5
        [HttpPost]
        public IActionResult Edit(int id, Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            productoRepository.ActualizarProducto(id, producto);
            return RedirectToAction("Index");
        }

        // GET: /Productos/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var producto = productoRepository.GetById(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // POST: /Productos/DeleteConfirmed/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            productoRepository.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}
