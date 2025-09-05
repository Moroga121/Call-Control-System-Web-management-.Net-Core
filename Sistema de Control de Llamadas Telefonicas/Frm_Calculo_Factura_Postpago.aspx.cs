using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_de_Control_de_Llamadas_Telefonicas.Calculo_Factura_Postpago;
using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web14 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            ObtenerDF();

        }

        private void ObtenerDF()
        {


            try
            {

                // Uso explícito del namespace para evitar ambigüedad
                Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.ServiceClient linea =
                    new Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.ServiceClient();

                List<Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.Clase_Nuevas_Lineas> planes =
                    linea.ObtenerDatosFactura().ToList();

                gv_planes.DataSource = planes;
                gv_planes.DataBind();

                linea.Close();





            }
            catch (Exception ex)
            {

                lblMensaje.Text = "Error al cargar lineas: " + ex.Message;

            }


        }


        protected void btn_calcular_Click(object sender, EventArgs e)
        {


            try
            {
                Calculo_Factura_Postpago.ServiceClient cliente = new Calculo_Factura_Postpago.ServiceClient();

                if (validarFechas(cld_fecha_calculo.SelectedDate, cld_fecha_maxima.SelectedDate))
                {


                    Calculo_Factura_Postpago.Clase_Factura factura = new Calculo_Factura_Postpago.Clase_Factura
                    {

                        Fecha_Calculo = cld_fecha_calculo.SelectedDate,
                        Fecha_Maxima = cld_fecha_maxima.SelectedDate,


                    };

                    var respuesta = cliente.Calcular_Factura(factura);



                    if (respuesta.Resultado)
                    {
                        lblMensaje.Text = "Cálculo Realizado correctamente: " + respuesta.Mensaje;

                    }
                    else
                    {
                        lblMensaje.Text = "Error: " + respuesta.Mensaje;

                    }

                    cliente.Close();
                }
                else {
                    lblMensaje.Text = "Error en las fechas, deben se antes de la fecha maxima con 3 dias de atelacion";

                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error de conexión: " + ex.Message;

            }


        }
        private bool validarFechas(DateTime f_calculo  , DateTime f_maxima )
        {
            if (f_calculo < f_maxima)
            {
                int diasDiferencia = (f_maxima - f_calculo).Days;
                if(diasDiferencia >= 3){
                    return true;
                }
            }
            return false;
        }
    }
}