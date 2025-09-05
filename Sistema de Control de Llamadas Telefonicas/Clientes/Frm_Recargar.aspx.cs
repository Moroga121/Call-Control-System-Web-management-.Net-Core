using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;
using Sistema_de_Control_de_Llamadas_Telefonicas.Recarga_Pago;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web18 : System.Web.UI.Page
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


            CargarLineasPrepago();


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

        protected void btn_recarga_Click(object sender, EventArgs e)
        {

            try
            {
                Sistema_de_Control_de_Llamadas_Telefonicas.Recarga_Pago.ServiceClient recargas_pagos =
                    new Sistema_de_Control_de_Llamadas_Telefonicas.Recarga_Pago.ServiceClient();
                Clase_Recarga_Pagos datos = new Clase_Recarga_Pagos
                {
                    Tipo_Plan = "prepago",
                    Num_Tel = txt_numero.Text.Trim(),
                    Saldo = int.Parse(txt_monto_recarga.Text.Trim())
                };

                // Llamar al método del servicio con parámetros del formulario
                var resultado = recargas_pagos.Recarga_Pago(
                   datos
                );

                // Mostrar mensaje en el label
                lblMensaje.Text = resultado.Mensaje;

                recargas_pagos.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error de conexión al servicio: " + ex.Message;
            }

        }
    }
}