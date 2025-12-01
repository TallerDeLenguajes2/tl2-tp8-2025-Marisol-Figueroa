using ClaseMVC.ViewModels.ProductoViewModels;

namespace ClaseMVC.Models;
public class Producto
{
    public Producto()
    {
    }

    public Producto(CrearProdutoViewModel productoView)
    {
        Descripcion = productoView.Descripcion;
        Precio = productoView.Precio;
    }
    public Producto(EditarProductoViewModel productoView)
    {
        Id = productoView.Id;
        Descripcion = productoView.Descripcion;
        Precio = productoView.Precio;
    }

    public int Id { get; set; }
    public string Descripcion { get; set; }
    public int Precio { get; set; }
}