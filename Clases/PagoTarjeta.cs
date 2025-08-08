using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public class PagoTarjeta : IPago
    {
        public bool Procesar(Cliente cliente, decimal monto)
        {
            Console.WriteLine("Pagando con tarjeta...");
            if (cliente.Saldo >= monto)
            {
                cliente.Saldo -= monto;
                Console.WriteLine("Pago con tarjeta exitoso.");
                return true;
            }
            Console.WriteLine("Fondos insuficientes.");
            return false;
        }
    }
}