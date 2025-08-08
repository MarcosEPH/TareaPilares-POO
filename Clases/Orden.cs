using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Tarea.Clases
{
    public class Orden
    {
        public Cliente Cliente;
        public Carrito Carrito;
        public bool Confirmada = false;

        public Orden(Cliente cliente, Carrito carrito)
        {
            Cliente = cliente;
            Carrito = carrito;
        }

        public void Resumen()
        {
            Console.WriteLine($"Cliente: {Cliente.Nombre}");
            Console.WriteLine("Productos:");
            Carrito.Ver();
            Console.WriteLine($"Total: {Carrito.Total()}");
        }

        public void Confirmar(IPago pago)
        {
            if (pago.Procesar(Cliente, Carrito.Total()))
            {
                Confirmada = true;
                Console.WriteLine("Compra confirmada.");
            }
            else
            {
                Console.WriteLine("No se pudo procesar el pago.");
            }
        }
    }
}