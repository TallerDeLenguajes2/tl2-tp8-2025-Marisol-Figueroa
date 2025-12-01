
using ClaseMVC.Models;

namespace ClaseMVC.ViewModels.ProductoViewModels
{
    public class ProductoViewModel
    {
        public ProductoViewModel()
        {
        }

        public ProductoViewModel(Producto producto)
        {
            Id = producto.Id;
            Descripcion = producto.Descripcion;
            Precio = producto.Precio;
        }
        
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int Precio { get; set; }
    }
}