using Sistema_de_Control_de_Llamadas_Telefonicas.Login_Usu;
using System;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Frm_Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            

                try
            {
                ServiceClient cliente = new ServiceClient();
                cliente.Close();
            }
            catch
            {
            }


        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {

            lbl_result.Text = "";

            try
            {
                ServiceClient cliente = new ServiceClient();

                Clase_Usuario_Autenticacion datos = new Clase_Usuario_Autenticacion
                {
                    usuario = txt_nombre_usuario.Text.Trim(),
                    contrasena = txt_contraseña.Text.Trim(),
                };

                var respuesta = cliente.Autenticar_Usuario(datos);

                if (respuesta.Resultado)
                {
                    // Guardar el tipo de usuario en la sesión

                    Session["Tipo_Usuario"] = respuesta.tipo;
                    Session["Usuario"] = respuesta.usuario;
                    Session["Identificacion"] = respuesta.identificacion;

                    // Redirigir según el tipo de usuario

                    if (respuesta.tipo == "Administrador")
                    {

                        Response.Redirect("Principal.aspx");
                    }
                    else if (respuesta.tipo == "Cliente")
                    {

                        Response.Redirect("Principal.aspx");
                    }
                    else
                    {
                        lbl_result.Text = "Tipo de usuario desconocido.";
                    }
                }
                else
                {
                    
                    lbl_result.Text = respuesta.Mensaje;
                }

                cliente.Close();
            }
            catch (Exception ex)
            {
                lbl_result.Text = "Error de conexión al servicio: " + ex.Message;
            }


        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Frm_Registro.aspx");
        }
    }
}