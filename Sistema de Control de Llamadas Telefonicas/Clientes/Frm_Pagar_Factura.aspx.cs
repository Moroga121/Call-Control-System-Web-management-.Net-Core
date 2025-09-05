using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web17 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                string numero = Request.QueryString["numero"];
                if (!string.IsNullOrEmpty(numero))
                {
                    txt_numero.Enabled = false;
                    txt_numero.Text = numero;
                }
            }

            CargarLineasPostpago();

        }


        private void CargarLineasPostpago()
        {
            try
            {
                string cedula = Session["Identificacion"]?.ToString();
                if (string.IsNullOrEmpty(cedula))
                {
                    lblMensaje.Text = "No se encontró la cédula del usuario en sesión.";
                    return;
                }

                // Llamar al método que trae las líneas por Cédula

                var cliente = new Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.ServiceClient();
                var lineas = cliente.ObtenerLineasPostpago(cedula).ToList();

                gv_lineas_postpago.DataSource = lineas;
                gv_lineas_postpago.DataBind();

                decimal totalFactura = lineas.Sum(l =>
                {
                    decimal valor;
                    return decimal.TryParse(l.Tarifa_Plan, out valor) ? valor : 0;
                });

                // Mostrar en un Label
                lbl_monto_factura.Text = totalFactura.ToString("N2");

                cliente.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar líneas: " + ex.Message;
            }
        }


    }
}