<%@ Page Title="" Language="C#" MasterPageFile="~/Master_Page.Master" AutoEventWireup="true" CodeBehind="Frm_Registrar_Administradores.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Formulario_web15" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="css/Registro_Administradores.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container">

        <div id="Titulo">

            <h1>Registrar Administradores</h1>

        </div>

        <asp:TextBox ID="txt_identificacion" runat="server" placeholder="Identificacion" CssClass="input-box"></asp:TextBox>

        <asp:TextBox ID="txt_nombre_usuario" runat="server" placeholder="Nombre de Usuario" CssClass="input-box"></asp:TextBox>

        <asp:TextBox ID="txt_nombre" runat="server" placeholder="Nombre" CssClass="input-box"></asp:TextBox>

        <asp:TextBox ID="txt_primer_apellido" runat="server" placeholder="Primer Apellido" CssClass="input-box"></asp:TextBox>

        <asp:TextBox ID="txt_segundo_apellido" runat="server" placeholder="Segundo Apellido" CssClass="input-box"></asp:TextBox>

        <asp:TextBox ID="txt_correo" runat="server" TextMode="Email" placeholder="Correo" CssClass="input-box"></asp:TextBox>

        <asp:TextBox ID="txt_contraseña" runat="server" TextMode="Password" placeholder="Contraseña" CssClass="input-box"></asp:TextBox>


        <script>
            function validarCampos() {

                // Identificación

                if (document.getElementById("<%= txt_identificacion.ClientID %>").value.trim() === "") {
                    alert("El campo Identificación es obligatorio.");
                    document.getElementById("<%= txt_identificacion.ClientID %>").focus();
                    return false;
                }

                // Nombre de usuario
                if (document.getElementById("<%= txt_nombre_usuario.ClientID %>").value.trim() === "") {
                    alert("El campo Nombre de Usuario es obligatorio.");
                    document.getElementById("<%= txt_nombre_usuario.ClientID %>").focus();
                    return false;
                }

                // Nombre
                if (document.getElementById("<%= txt_nombre.ClientID %>").value.trim() === "") {
                    alert("El campo Nombre es obligatorio.");
                    document.getElementById("<%= txt_nombre.ClientID %>").focus();
                    return false;
                }

                // Primer apellido
                if (document.getElementById("<%= txt_primer_apellido.ClientID %>").value.trim() === "") {
                    alert("El campo Primer Apellido es obligatorio.");
                    document.getElementById("<%= txt_primer_apellido.ClientID %>").focus();
                    return false;
                }

                // Segundo apellido
                if (document.getElementById("<%= txt_segundo_apellido.ClientID %>").value.trim() === "") {
                    alert("El campo Segundo Apellido es obligatorio.");
                    document.getElementById("<%= txt_segundo_apellido.ClientID %>").focus();
                    return false;
                }

                // Correo
                if (document.getElementById("<%= txt_correo.ClientID %>").value.trim() === "") {
                    alert("El campo Correo es obligatorio.");
                    document.getElementById("<%= txt_correo.ClientID %>").focus();
                    return false;
                }

                // Contraseña
                if (document.getElementById("<%= txt_contraseña.ClientID %>").value.trim() === "") {
                    alert("El campo Contraseña es obligatorio.");
                    document.getElementById("<%= txt_contraseña.ClientID %>").focus();
                    return false;
                }

                return true;
            }
        </script>

        <asp:Button ID="btn_nuevo" runat="server" Text="Nuevo" OnClick="btn_nuevo_Click" />

        <asp:Button ID="btn_registrarse" runat="server" Text="Registrarse" OnClick="btn_registrarse_Click" OnClientClick="return validarCampos();" />


        <div id="LabelResultado">

            <asp:Label ID="lbl_result" runat="server" Text=""></asp:Label>


        </div>


    </div>


    <asp:GridView ID="gv_admins" runat="server"
        CssClass="tabla-lineas"
        AutoGenerateColumns="false"
        EmptyDataText="No hay lineas para mostrar">
        <Columns>
            <asp:BoundField DataField="Cedula" HeaderText="Identificacion" />
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="PrimerApellido" HeaderText="Primer Apellido" />
            <asp:BoundField DataField="SegundoApellido" HeaderText="Segundo Apellido" />
            <asp:BoundField DataField="Correo" HeaderText="Correo" />
            <asp:BoundField DataField="Usuario" HeaderText="Usuario" />
            <asp:BoundField DataField="Contrasena" HeaderText="Contraseña" />
        </Columns>
    </asp:GridView>



</asp:Content>
