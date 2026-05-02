using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimerProyecto
{
    internal class Factura
    {
        int numeroFactura;
        string nitCliente;
        DateTime fechaVenta;
        bool entregado;

        public int NumeroFactura { get => numeroFactura; set => numeroFactura = value; }
        public string NitCliente { get => nitCliente; set => nitCliente = value; }
        public DateTime FechaVenta { get => fechaVenta; set => fechaVenta = value; }
        public bool Entregado { get => entregado; set => entregado = value; }
    }
}
