using Sistema_de_Control_de_Llamadas_Telefonicas.Registrar_Usuarios;
using System;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Frm_Registro : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_registrarse_Click(object sender, EventArgs e)
        {
            lbl_result.Text = "";

            try
            {
                // 1. Crear cliente del servicio
                ServiceClient cliente = new ServiceClient();

                // 2. Crear objeto con datos de login
                Clase_Usuarios datos = new Clase_Usuarios
                {

                    identificacion = txt_identificacion.Text.Trim(),
                    nombre = txt_nombre.Text.Trim(),
                    primer_apellido = txt_primer_apellido.Text.Trim(),
                    segundo_apellido = txt_segundo_apellido.Text.Trim(),
                    correo = txt_correo.Text.Trim(),
                    contrasena = txt_contraseña.Text.Trim(),
                    usuario = txt_nombre_usuario.Text.Trim(),
                    estado = "activo",
                    tipo = "Cliente"


                };

                // 3. Llamar al servicio
                var respuesta = cliente.Registrar_Usuarios(datos);

                // 4. Verificar respuesta
                if (respuesta.Resultado)
                {
                    // Usuario autenticado → Redirigir a la página principal
                    Response.Redirect("Frm_Login.aspx");
                }
                else
                {
                    // Mostrar mensaje de error del servicio
                    lbl_result.Text = respuesta.Mensaje;
                }

                cliente.Close();
            }
            catch (Exception ex)
            {
                lbl_result.Text = "Error de conexión al servicio: " + ex.Message;
            }
        }

        protected void btn_iniciar_sesion_Click(object sender, EventArgs e)
        {
            Response.Redirect("Frm_Login.aspx");
        }
    }
}