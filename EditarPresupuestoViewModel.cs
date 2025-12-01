using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using ClaseMVC.Models;


namespace ClaseMVC.ViewModels.PresupuestoViewModels
{
    public class EditarPresupuestoViewModel
    {
        public EditarPresupuestoViewModel()
        {
        }

        public EditarPresupuestoViewModel(Presupuesto presupuesto)
        {
           nombreDestinatario=presupuesto.nombreDestinatario;
           FechaCreacion = presupuesto.FechaCreacion;
        }
         
        [Required(ErrorMessage = "El nombre o email del destinatario es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
        public string NombreDestinatario { get; set; }
         
        [Required(ErrorMessage = "La fecha de creación es obligatoria.")]
        [DataType(DataType.Date)]
        //[FechaNoFutura(ErrorMessage = "La fecha no puede ser mayor a la fecha actual.")]
        public DateTime FechaCreacion { get; set; }
        
    }
}