using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public interface IPago
    {
        bool Procesar(Cliente cliente, decimal monto);
    }
}