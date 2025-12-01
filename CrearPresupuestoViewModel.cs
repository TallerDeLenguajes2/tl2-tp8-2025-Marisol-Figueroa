
using System.ComponentModel.DataAnnotations;

namespace ClaseMVC.ViewModels.PresupuestoViewModels

{
    public class CrearPresupuestoViewModel
    {

        [Required(ErrorMessage = "El nombre o email del destinatario es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
        public string NombreDestinatario { get; set; }

        
        [Required(ErrorMessage = "La fecha de creación es obligatoria.")]
        [DataType(DataType.Date)]
        //[FechaNoFutura(ErrorMessage = "La fecha no puede ser mayor a la fecha actual.")]
        public DateTime FechaCreacion { get; set; }
    }
}