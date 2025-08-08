using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public abstract class Producto
    {
        public string Nombre;
        public string Categoria;
        public decimal Precio;
        public decimal Descuento; 

        public Producto(string nombre, string categoria, decimal precio, decimal descuento = 0)
        {
            Nombre = nombre;
            Categoria = categoria;
            Precio = precio;
            Descuento = descuento;
        }

        public virtual decimal PrecioFinal()
        {
            return Precio - (Precio * Descuento / 100);
        }

        public override string ToString()
        {
            return $"{Nombre} - {Categoria} - ${PrecioFinal()}";
        }
    }
}