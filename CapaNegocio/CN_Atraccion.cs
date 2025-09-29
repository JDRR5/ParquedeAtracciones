using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using CapaDatos;
namespace CapaNegocio
{
    public class CN_Atraccion
    {
        /*
         * Que los metodos solo reciban strings
         * y convertirlas para llamar a los metodos
         * de la capa de datos ejemplo:
         */
        public void AgregarAtraccion(string CodigoAtraccion, string NombreAtraccion, string PrecioEntrada, string CapacidadMaxima)
        {
            if(!int.TryParse(CodigoAtraccion, out int codigo))
            {
                throw new Exception("Formato invalido.");
            }

            if (!double.TryParse(PrecioEntrada, out double  precio))
            {
                throw new Exception("Formato invalido.");
            }

            if (!int.TryParse(CapacidadMaxima, out int capacidad))
            {
                throw new Exception("Formato invalido");
            }
            // aca llamamos al metodo del repositorio
            // obj.AgregarAtraccion(codigo, NombreAtraccion, precio, capacidad);
        }
    }
}
