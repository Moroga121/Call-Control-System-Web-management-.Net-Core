using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_de_Control_de_Llamadas_Telefonicas.Registrar_Usuarios;
using Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Formulario_web15 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            Inputs_Ocultos();
            CargarAdmins();

           
        }

        public void Inputs_Ocultos()
        {

            txt_identificacion.Visible = false;
            txt_nombre_usuario.Visible = false;
            txt_nombre.Visible = false;
            txt_primer_apellido.Visible = false;
            txt_segundo_apellido.Visible = false;
            txt_correo.Visible = false;
            txt_contraseña.Visible = false;
            btn_registrarse.Visible = false;

        }

        public void Mostrar_Inputs()
        {

            txt_identificacion.Visible = true;
            txt_nombre_usuario.Visible = true;
            txt_nombre.Visible = true;
            txt_primer_apellido.Visible = true;
            txt_segundo_apellido.Visible = true;
            txt_correo.Visible = true;
            txt_contraseña.Visible = true;
            btn_registrarse.Visible = true;

        }

        private void CargarAdmins()
        {
            try
            {
                // Crear el cliente del WCF
                var cliente = new Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.ServiceClient();

                // Llamar al método ObtenerAdmins
                var adminsProxy = cliente.ObtenerAdmins();

                // Convertir a lista local (para evitar problemas de serialización)
                var admins = adminsProxy.Select(a => new Sistema_de_Control_de_Llamadas_Telefonicas.Nuevas_Lineas.Clase_Nuevas_Lineas
                {
                    Cedula = a.Cedula,
                    Nombre = a.Nombre,
                    PrimerApellido = a.PrimerApellido,
                    SegundoApellido = a.SegundoApellido,
                    Correo = a.Correo,
                    Usuario = a.Usuario,
                    Contrasena = a.Contrasena
                }).ToList();

                // Asignar al GridView
                gv_admins.DataSource = admins;
                gv_admins.DataBind();

                // Cerrar el cliente
                cliente.Close();
            }
            catch (Exception ex)
            {
                // Mostrar el error en un Label
                lbl_result.Text = "Error al cargar administradores: " + ex.Message;
            }
        }

        protected void btn_nuevo_Click(object sender, EventArgs e)
        {

            Mostrar_Inputs();

        }

        protected void btn_registrarse_Click(object sender, EventArgs e)
        {

            lbl_result.Text = "";

            try
            {
                Sistema_de_Control_de_Llamadas_Telefonicas.Registrar_Usuarios.ServiceClient usuario =
                    new Sistema_de_Control_de_Llamadas_Telefonicas.Registrar_Usuarios.ServiceClient();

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
                    tipo = "Administrador"


                };

                // 3. Llamar al servicio
                var respuesta = usuario.Registrar_Usuarios(datos);

                usuario.Close();
            }
            catch (Exception ex)
            {
                lbl_result.Text = "Error de conexión al servicio: " + ex.Message;
            }

        }
    }
}