using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class Juego
    {
        int CodigoJuego { get; set; }
        string NombreJuego { get; set; }
        int Duracion { get; set; }

        string Categoria { get; set; }

        public Juego() { }
        public Juego(int CodigoJuego, string NombreJuego, int Duracion, string Categoria)
        {
            this.CodigoJuego = CodigoJuego;
            this.NombreJuego = NombreJuego;
            this.Duracion = Duracion;
            this.Categoria = Categoria;
        }    
    }
}
