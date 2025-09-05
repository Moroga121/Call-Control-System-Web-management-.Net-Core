using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web16 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            CargarLineasPrepago();
            CargarLineasPostpago();

        }

        private void CargarLineasPrepago()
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
                var lineas = cliente.ObtenerNumeroPorCedula(cedula).ToList();

                gv_lineas_prepago.DataSource = lineas;
                gv_lineas_prepago.DataBind();

                cliente.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar líneas: " + ex.Message;
            }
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

                cliente.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar líneas: " + ex.Message;
            }
        }

        protected void gv_lineas_prepago_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Recuperar el número seleccionado desde DataKeys

            string numeroSeleccionado = gv_lineas_prepago.SelectedDataKey.Value.ToString();

            // Guardar en QueryString y redirigir

            Response.Redirect("Frm_Recargar.aspx?numero=" + numeroSeleccionado);

        }

        protected void gv_lineas_postpago_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Recuperar el número seleccionado desde DataKeys

            string numeroSeleccionado = gv_lineas_postpago.SelectedDataKey.Value.ToString();

            // Guardar en QueryString y redirigir

            Response.Redirect("Frm_Pagar_Factura.aspx?numero=" + numeroSeleccionado);


        }
    }
}