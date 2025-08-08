using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public class Carrito
    {
        public List<Producto> productos = new List<Producto>();
        private decimal impuesto = 0.12m;

        public void Agregar(Producto p)
        {
            productos.Add(p);
        }

        public void Quitar(int index)
        {
            if (index >= 0 && index < productos.Count)
                productos.RemoveAt(index);
        }

        public void Ver()
        {
            if (productos.Count == 0)
            {
                Console.WriteLine("Carrito vacío.");
                return;
            }
            for (int i = 0; i < productos.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {productos[i]}");
            }
        }

        public decimal Total()
        {
            decimal subtotal = productos.Sum(p => p.PrecioFinal());
            return subtotal + (subtotal * impuesto);
        }
    }
}