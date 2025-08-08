using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public class PagoTransferencia : IPago
    {
        public bool Procesar(Cliente cliente, decimal monto)
        {
            Console.WriteLine("Pagando por transferencia...");
            if (cliente.Saldo >= monto)
            {
                cliente.Saldo -= monto;
                Console.WriteLine("Transferencia exitosa.");
                return true;
            }
            Console.WriteLine("Saldo insuficiente.");
            return false;
        }
    }
}