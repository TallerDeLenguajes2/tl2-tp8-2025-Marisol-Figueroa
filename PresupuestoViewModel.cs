using ClaseMVC.Models;


namespace ClaseMVC.ViewModels.PresupuestoViewModels 
{  
    public class PresupuestoViewModel
    {
        public PresupuestoViewModel()
        {
        }

        public PresupuestoViewModel(Presupuesto presupuesto)
        {
           
           nombreDestinatario=presupuesto.nombreDestinatario;
           FechaCreacion = presupuesto.FechaCreacion;
           
        }
        
        public string nombreDestinatario { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}