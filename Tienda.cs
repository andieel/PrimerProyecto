using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimerProyecto
{
    internal class Tienda
    {
        public static List<Producto> productos = new List<Producto>();
        public static List<Cliente> cliente = new List<Cliente>();
        public static List<Factura> facturas = new List<Factura>();
        public static List<DetalleFactura> detalleFacturas = new List<DetalleFactura>();
    }
}
