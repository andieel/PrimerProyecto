using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimerProyecto
{
    internal class Producto
    {
        string codigo;
        string nombreProducto;
        string marca;
        decimal precioCompra;
        decimal precioVenta;
        int cantidadExistencia;

        public string Codigo { get => codigo; set => codigo = value; }
        public string NombreProducto { get => nombreProducto; set => nombreProducto = value; }
        public string Marca { get => marca; set => marca = value; }
        public decimal PrecioCompra { get => precioCompra; set => precioCompra = value; }
        public decimal PrecioVenta { get => precioVenta; set => precioVenta = value; }
        public int CantidadExistencia { get => cantidadExistencia; set => cantidadExistencia = value; }
    }
}
