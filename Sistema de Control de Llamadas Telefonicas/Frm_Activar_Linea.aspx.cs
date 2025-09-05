using Sistema_de_Control_de_Llamadas_Telefonicas.Activar_Desactivar_Linea;
using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web12 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            CargarLineas();

        }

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

        protected void gvLineas_SelectedIndexChanged(object sender, EventArgs e)
        {

            GridViewRow fila = gvLineas.SelectedRow;
            txt_numero.Text = fila.Cells[1].Text;
            txt_identificador_tarjeta.Text = fila.Cells[2].Text;
            txt_ID_Tel.Text = fila.Cells[3].Text;
            txt_tipo_linea.Text = fila.Cells[4].Text;

        }

        protected void btn_activar_Click(object sender, EventArgs e)
        {

            try
            {
                Activar_Desactivar_Linea.ServiceClient cliente = new Activar_Desactivar_Linea.ServiceClient();

                Activar_Desactivar_Linea.Clase_Activar_Desactivar nuevaLinea = new Activar_Desactivar_Linea.Clase_Activar_Desactivar
                {
                    Num_Tel = txt_numero.Text.Trim(),
                    ID_Tarjeta = txt_identificador_tarjeta.Text.Trim(),
                    ID_telefono = txt_ID_Tel.Text.Trim(),
                    Tipo_Plan = txt_tipo_linea.Text.Trim(),
                    ID_Cliente = txt_ID_cliente.Text.Trim(),
                    Estado = "activar"
                };

                var respuesta = cliente.Activar_Descativar_Linea(nuevaLinea);


                
                if (respuesta.Resultado)
                {
                    lblMensaje.Text = "Línea activada correctamente: " + respuesta.Mensaje;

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

        protected void btn_desactivar_Click(object sender, EventArgs e)
        {

            try
            {
                Activar_Desactivar_Linea.ServiceClient cliente = new Activar_Desactivar_Linea.ServiceClient();

                Activar_Desactivar_Linea.Clase_Activar_Desactivar nuevaLinea = new Activar_Desactivar_Linea.Clase_Activar_Desactivar
                {
                    Num_Tel = txt_numero.Text.Trim(),
                    ID_Tarjeta = txt_identificador_tarjeta.Text.Trim(),
                    ID_telefono = txt_ID_Tel.Text.Trim(),
                    Tipo_Plan = txt_tipo_linea.Text.Trim(),
                    ID_Cliente = txt_ID_cliente.Text.Trim(),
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
    }
}