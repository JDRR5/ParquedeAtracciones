using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using CapaNegocio;

namespace CapaPresentacion
{
	public partial class Atraccion : System.Web.UI.Page
	{
		private readonly CN_Atraccion objAtraccion= new CN_Atraccion();
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				// hago toda la logica de llamar a capa de negocio
				//objAtraccion.AgregarAtraccion(.....)
				// lblMensaje.Text = "Atraccion agregada con exito.";
			} catch(Exception err)
			{
				// lblMensaje.Text = "Error: " + err.Message;
			}
		}
	}
}