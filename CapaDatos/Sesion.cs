using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class Sesion
    {
        int idSesion {  get; set; }

        int CodigoAtraccion { get; set; }
        int CodigoJuego { get; set; }
        int NumeroZona { get; set; }
        int HoraInicio { get; set; }
        int BoletosVendidos { get; set; }
        public Sesion() { }
        public Sesion(int idSesion, int CodigoAtraccion, int CodigoJuego, int NumeroZona, int HoraInicio)
        {
            this.idSesion = idSesion;
            this.CodigoAtraccion = CodigoAtraccion;
            this.CodigoJuego = CodigoJuego;
            this.NumeroZona = NumeroZona;
            this.HoraInicio = HoraInicio;
            this.BoletosVendidos = BoletosVendidos;
        }
    }
}
