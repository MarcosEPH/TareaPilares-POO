using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea.Clases
{
    public class Cliente
    {
        public string Nombre;
        public decimal Saldo;
        public decimal Puntos;

        public Cliente(string nombre, decimal saldo, decimal puntos)
        {
            Nombre = nombre;
            Saldo = saldo;
            Puntos = puntos;
        }
    }
}