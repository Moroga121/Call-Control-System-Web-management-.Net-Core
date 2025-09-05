using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web19 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            CargarLineasPrepago();
            CargarLineasPostpago();

            
        }

        #region "Método para Desactivar"

        private void Cargar_Devo(string num_tel)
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
                var lineas = cliente.Obtener_Devo(cedula, num_tel).ToList();

                if (lineas != null && lineas.Count > 0)
                {
                    var primeraLinea = lineas[0];

                    

                    Desactivar_Linea(primeraLinea.Num_Tel, primeraLinea.ID_Tarjeta, primeraLinea.ID_Telefono, primeraLinea.Tipo_Plan, primeraLinea.Cedula);
                }
                else
                {
                    lblMensaje.Text = "No se encontraron líneas disponibles para esta cédula.";
                }

                cliente.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al cargar líneas: " + ex.Message;
            }



        }


        private void Desactivar_Linea(string numero, string idTarjeta, string idTelefono, string tipoPlan, string cedula)
        {
            try
            {
                Activar_Desactivar_Linea.ServiceClient cliente = new Activar_Desactivar_Linea.ServiceClient();

                Activar_Desactivar_Linea.Clase_Activar_Desactivar nuevaLinea = new Activar_Desactivar_Linea.Clase_Activar_Desactivar
                {
                    Num_Tel = numero,
                    ID_Tarjeta = idTarjeta,
                    ID_telefono = idTelefono,
                    Tipo_Plan = tipoPlan,
                    ID_Cliente = cedula,
                    Estado = "desactivar"
                };

                var respuesta = cliente.Activar_Descativar_Linea(nuevaLinea);



                if (respuesta.Resultado)
                {
                    lblMensaje.Text = "Línea desactivada correctamente: " + respuesta.Mensaje;

                }
                else
                {
                    lblMensaje.Text = "Error: " + respuesta.Mensaje;

                }

                cliente.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error de conexión: " + ex.Message;

            }
        }

        #endregion

        #region "Método para Cragar Lineas Prepago"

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

        #endregion

        #region "Método para Cargar Lineas Postpago"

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

        #endregion

        protected void gv_lineas_prepago_SelectedIndexChanged(object sender, EventArgs e)
        {

            GridViewRow fila_pre = gv_lineas_prepago.SelectedRow;
            Cargar_Devo(fila_pre.Cells[1].Text);


        }

        protected void gv_lineas_postpago_SelectedIndexChanged(object sender, EventArgs e)
        {

            GridViewRow fila_pre = gv_lineas_postpago.SelectedRow;
            Cargar_Devo(fila_pre.Cells[1].Text);

        }

        protected void gv_lineas_prepago_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            foreach (TableCell cell in e.Row.Cells)
            {
                foreach (Control ctrl in cell.Controls)
                {
                    if (ctrl is LinkButton lb && lb.CommandName == "Select")
                    {
                        lb.OnClientClick = "return confirm('¿Está seguro que desea devolver esta línea?');";
                        return;
                    }
                }
            }

        }

        protected void gv_lineas_postpago_RowDataBound(object sender, GridViewRowEventArgs e)
        {


            if (e.Row.RowType != DataControlRowType.DataRow) return;

            foreach (TableCell cell in e.Row.Cells)
            {
                foreach (Control ctrl in cell.Controls)
                {
                    if (ctrl is LinkButton lb && lb.CommandName == "Select")
                    {
                        lb.OnClientClick = "return confirm('¿Está seguro que desea devolver esta línea?');";
                        return;
                    }
                }
            }


        }
    }
}