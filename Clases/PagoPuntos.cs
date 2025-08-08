using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public class PagoPuntos : IPago
    {
        public bool Procesar(Cliente cliente, decimal monto)
        {
            Console.WriteLine("Pagando con puntos...");
            decimal puntosNecesarios = monto * 10; 
            if (cliente.Puntos >= puntosNecesarios)
            {
                cliente.Puntos -= puntosNecesarios;
                Console.WriteLine("Pago con puntos exitoso.");
                return true;
            }
            Console.WriteLine("Puntos insuficientes.");
            return false;
        }
    }
}