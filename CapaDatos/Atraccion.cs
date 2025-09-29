using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class Atraccion
    {
        int CodigoAtraccion { get; set; }
        string NombreAtraccion { get; set; }
        double PrecioEntrada { get; set; }
        int CapacidadMaxima { get; set; }

        public Atraccion() { }
        public Atraccion( int CodigoAtraccion, string NombreAtraccion, double PrecioEntrada, int CapacidadMaxima)
        {
            this.CodigoAtraccion = CodigoAtraccion;
            this.CapacidadMaxima = CapacidadMaxima;
            this.NombreAtraccion = NombreAtraccion;
            this.PrecioEntrada = PrecioEntrada;
        }
    }
}
