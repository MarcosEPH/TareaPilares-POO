using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public class ProductoDigital : Producto
    {
        public double TamanoMB;

        public ProductoDigital(string nombre, string categoria, decimal precio, double tamanoMB, decimal descuento = 0)
            : base(nombre, categoria, precio, descuento)
        {
            TamanoMB = tamanoMB;
        }
    }
}