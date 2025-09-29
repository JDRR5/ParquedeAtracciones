using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using CapaNegocio;
namespace CapaPresentacion
{
	public partial class Sesion : System.Web.UI.Page
	{
		private readonly CN_Sesion objSesion = new CN_Sesion();
		protected void Page_Load(object sender, EventArgs e)
		{

		}
	}
}