using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public class ProductoFisico : Producto
    {
        public decimal Peso;

        public ProductoFisico(string nombre, string categoria, decimal precio, decimal peso, decimal descuento = 0)
            : base(nombre, categoria, precio, descuento)
        {
            Peso = peso;
        }

        public override decimal PrecioFinal()
        {
            return base.PrecioFinal() + (Peso * 0.5m);
        }
    }
}