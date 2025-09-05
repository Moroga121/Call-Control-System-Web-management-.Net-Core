using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;
using Sistema_de_Control_de_Llamadas_Telefonicas.Agregar_Linea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web11 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                CargarLineas();
            }

        }

        #region "Método para Cargar Lineas"
        private void CargarLineas()
        {


            try
            {

                // Uso explícito del namespace para evitar ambigüedad
                Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.ServiceClient linea =
                    new Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.ServiceClient();

                List<Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.Clase_Nuevas_Lineas> lineas_libres =
                    linea.ObtenerLineas().ToList();

                gvLineas.DataSource = lineas_libres;
                gvLineas.DataBind();

                linea.Close();





            }
            catch (Exception ex)
            {

                lblMensaje.Text = "Error al cargar lineas: " + ex.Message;

            }


        }

        #endregion


        protected void gvLineas_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            try
            {
                string numeroTelefono = gvLineas.DataKeys[e.RowIndex].Value.ToString();

                var cliente = new Agregar_Linea.ServiceClient();
                var respuesta = cliente.EliminarLinea(numeroTelefono);

                lblMensaje.Text = respuesta.Mensaje;
                lblMensaje.ForeColor = respuesta.Resultado ? System.Drawing.Color.Green : System.Drawing.Color.Red;

                if (respuesta.Resultado)
                    CargarLineas();

                cliente.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al eliminar: " + ex.Message;
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }


        }

        protected void btn_agregar_Click(object sender, EventArgs e)
        {

            try
            {
                Agregar_Linea.ServiceClient cliente = new Agregar_Linea.ServiceClient();

                Agregar_Linea.Clase_Linea_Tel nuevaLinea = new Agregar_Linea.Clase_Linea_Tel
                {
                    Num_Tel = txt_numero.Text.Trim(),
                    ID_telefono = txtx_identificador_telefono.Text.Trim(),
                    ID_Tarjeta = txt_identificador_tarjeta.Text.Trim(),
                    Tipo_Plan = ddl_tipo_linea.SelectedValue,
                    Estado = "disponible"
                };

                var respuesta = cliente.AgregarLinea(nuevaLinea);


                // 4. Mostrar el resultado
                if (respuesta.Resultado)
                {
                    lblMensaje.Text = "Línea agregada correctamente: " + respuesta.Mensaje;

                    CargarLineas();
                    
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

        protected void gvLineas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Encuentra el botón de eliminación

                LinkButton btnEliminar = (LinkButton)e.Row.Cells[0].Controls[0];
                if (btnEliminar != null && btnEliminar.CommandName == "Delete")
                {
                    // Agrega confirmación de JavaScript

                    btnEliminar.OnClientClick = "return confirm('¿Está seguro que desea eliminar esta línea?');";
                }
            }
        }
    }
}