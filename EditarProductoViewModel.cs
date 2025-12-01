using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using ClaseMVC.Models;

namespace ClaseMVC.ViewModels.ProductoViewModels
{
    public class EditarProductoViewModel
    {
        public EditarProductoViewModel()
        {
        }

        public EditarProductoViewModel(Producto producto)
        {
            Id = producto.Id;
            Descripcion = producto.Descripcion;
            Precio = producto.Precio;
        }

        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "La descrip es requerida")]
        public string Descripcion { get; set; }
        
        [Required(ErrorMessage = "El precio es requerido")]
        public int Precio { get; set; }
    }
}