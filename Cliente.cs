using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimerProyecto
{
    internal class Cliente
    {
        string nit;
        string nombreCliente;
        string apellido;
        string direccion;
        string telefono;

        public string Nit { get => nit; set => nit = value; }
        public string NombreCliente { get => nombreCliente; set => nombreCliente = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Telefono { get => telefono; set => telefono = value; }
    }
}
