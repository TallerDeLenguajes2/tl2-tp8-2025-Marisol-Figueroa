using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ClaseMVC.Models;
using ClaseMVC.ViewModels.ProductoViewModels;

namespace ClaseMVC.Controllers;

public class ProductoController : Controller
{
    private readonly ILogger<ProductoController> _logger;
    private readonly ProductoRepository _productoRepotitory;

    public ProductoController(ILogger<ProductoController> logger)
    {
        _logger = logger;
        _productoRepotitory = new ProductoRepotitory();
    }

    public IActionResult Index()
    {
        var productos = _productoRepotitory.GetAll();

        var productosViewModel = new List<ProductoViewModel>();

        foreach (var item in productos)
        {
            var productVm = new ProductoViewModel(item);
            productosViewModel.Add(productVm);
        }

        return View(productosViewModel);
    }


    public IActionResult Index2()
    {
        var productos = _productoRepotitory.GetAll();

        var productosViewModel = productos.Select(p => new ProductoViewModel(p)).ToList();

        return View(productosViewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        //var producto = new Producto();
        var productVm = new CrearProdutoViewModel();
        return View(productVm);
    }

    [HttpPost]
    public IActionResult Create(CrearProdutoViewModel productoVm)
    {
        //transformar ese vm -> model
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Create");
        }
        var producto = new Producto(productoVm);
        _productoRepotitory.Create(producto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var producto = _productoRepotitory.GetProduct(id);

        if (producto is null) RedirectToAction("Index");

        var productoVm = new EditarProductoViewModel(producto);

        return View(productoVm);
    }

    [HttpPost]
    public IActionResult Edit(EditarProductoViewModel productoVm)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Index");
        }
        var producto = new Producto(productoVm);
        _productoRepotitory.Update(producto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var producto = _productoRepotitory.GetProduct(id);
        
        if (producto is null)
        {
            return RedirectToAction("Index");
        }

        _productoRepotitory.Delete(id);

        return RedirectToAction("Index");
    }

}
