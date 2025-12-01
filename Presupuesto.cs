using System;
using System.Collections.Generic;
using System.Linq;
using ClaseMVC.ViewModels.PresupuestoViewModels;

namespace ClaseMVC.Models;

public class Presupuesto
{
        public int IdPresupuesto { get; set; }
        public string nombreDestinatario { get; set; } = "";
        public DateTime FechaCreacion { get; set; }
        public List<PresupuestoDetalle> detalle { get; set; } = new();

        public double MontoPresupuesto()
        {
            return detalle.Sum(d => d.producto.precio * d.cantidad);
        }

        public double MontoPresupuestoConIva()
        {
            return MontoPresupuesto() * 1.21;
        }

        public int CantidadProductos()
        {
            return detalle.Sum(d => d.cantidad);
        }
}

