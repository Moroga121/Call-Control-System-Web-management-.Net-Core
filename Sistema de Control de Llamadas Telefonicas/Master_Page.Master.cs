using System;

namespace Sistema_de_Control_de_Llamadas_Telefonicas
{
    public partial class Master_Page : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            // Si hay sesión iniciada, ocultar links según tipo de usuario
            if (Session["Tipo_Usuario"] != null)
            {
                string tipoUsuario = Session["Tipo_Usuario"].ToString();
                MostrarLinksPorTipo(tipoUsuario);
            }


            if (Session["Usuario"] != null)
            {
                lbl_msj.Text = "Bienvenido " + Session["Usuario"].ToString();
            }
            else
            {
                lbl_msj.Text = ""; 
            }


        }


        public void MostrarLinksPorTipo(string tipoUsuario)
        {
            if (tipoUsuario == "Cliente")
            {

                // Links Clientes

                Link_Mostrar_Lineas.Visible = true;
                Link_Recarga_Saldo.Visible = true;
                Link_Pagar_Factura.Visible = true;
                Link_Devolucion_Lineas.Visible = true;


                // Links Admin

                Link_Nueva_Linea.Visible = false;
                Link_Activar_Linea.Visible = false;
                Link_Desactivar_Linea.Visible = false;
                Link_Clacular_Facturacion.Visible = false;
                Link_Agregar_Nuevos_Admins.Visible = false;
                
            }
            else if (tipoUsuario == "Administrador")
            {
                // Links Admin

                Link_Nueva_Linea.Visible = true;
                Link_Activar_Linea.Visible = true;
                Link_Desactivar_Linea.Visible = true;
                Link_Clacular_Facturacion.Visible = true;
                Link_Agregar_Nuevos_Admins.Visible = true;

                // Links Clientes

                Link_Mostrar_Lineas.Visible = false;
                Link_Recarga_Saldo.Visible = false;
                Link_Pagar_Factura.Visible = false;
                Link_Devolucion_Lineas.Visible=false;
            }

        }

        protected void btn_CerrarSesion_Click(object sender, EventArgs e)
        {

            // Limpiar toda la sesión

            Session.Clear();
            Session.Abandon();

            // Redirigir al login

            Response.Redirect(ResolveUrl("~/Frm_Login.aspx"));


        }
    }
}