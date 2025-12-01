
using System.ComponentModel.DataAnnotations;

namespace ClaseMVC.ViewModels.ProductoViewModels
{
    public class CrearProdutoViewModel
    {
        [Required(ErrorMessage = "La descripcion es requerida")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        public int Precio { get; set; }
    }
}