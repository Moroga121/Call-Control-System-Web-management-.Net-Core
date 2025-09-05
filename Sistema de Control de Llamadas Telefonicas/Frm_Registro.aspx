<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Registro.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Frm_Registro" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <link href="css/Registro.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <!-- Lado Izquierdo -->
            <div class="welcome-section">

                <h2>Hola, Bienvenido!</h2>
                <p>Ya tiene una Cuenta?</p>
                <asp:Button ID="btn_iniciar_sesion" runat="server" Text="Iniciar Sesion" CssClass="register-btn" OnClick="btn_iniciar_sesion_Click" />

            </div>

            <!-- Lado Derecho -->

            <div class="login-section">

                <h2>Apartado de Registro</h2>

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
                        let identificacion = document.getElementById("<%= txt_identificacion.ClientID %>").value.trim();

                        if (identificacion === "") {
                            alert("El campo Identificación es obligatorio.");
                            document.getElementById("<%= txt_identificacion.ClientID %>").focus();
                            return false;
                        }

                        if (!/^[0-9]+$/.test(identificacion)) {
                            alert("El campo Identificación solo puede contener números, sin letras ni caracteres especiales.");
                            document.getElementById("<%= txt_identificacion.ClientID %>").focus();
                            return false;
                        }

                        // Nombre de usuario
                        let usuario = document.getElementById("<%= txt_nombre_usuario.ClientID %>").value.trim();
                        if (usuario === "") {
                            alert("El campo Nombre de Usuario es obligatorio.");
                            document.getElementById("<%= txt_nombre_usuario.ClientID %>").focus();
                            return false;
                        }
                        if (!/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/.test(usuario)) {
                            alert("El campo Nombre de Usuario solo puede contener letras y espacios, sin números ni símbolos.");
                            document.getElementById("<%= txt_nombre_usuario.ClientID %>").focus();
                            return false;
                        }

                        // Nombre
                        let nombre = document.getElementById("<%= txt_nombre.ClientID %>").value.trim();
                        if (nombre === "") {
                            alert("El campo Nombre es obligatorio.");
                            document.getElementById("<%= txt_nombre.ClientID %>").focus();
                            return false;
                        }
                        if (!/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/.test(nombre)) {
                            alert("El campo Nombre solo puede contener letras y espacios, sin números ni símbolos.");
                            document.getElementById("<%= txt_nombre.ClientID %>").focus();
                            return false;
                        }

                        // Primer apellido
                        let primerApellido = document.getElementById("<%= txt_primer_apellido.ClientID %>").value.trim();
                        if (primerApellido === "") {
                            alert("El campo Primer Apellido es obligatorio.");
                            document.getElementById("<%= txt_primer_apellido.ClientID %>").focus();
                            return false;
                        }
                        if (!/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/.test(primerApellido)) {
                            alert("El campo Primer Apellido solo puede contener letras y espacios, sin números ni símbolos.");
                            document.getElementById("<%= txt_primer_apellido.ClientID %>").focus();
                            return false;
                        }

                        // Segundo apellido
                        let segundoApellido = document.getElementById("<%= txt_segundo_apellido.ClientID %>").value.trim();
                        if (segundoApellido === "") {
                            alert("El campo Segundo Apellido es obligatorio.");
                            document.getElementById("<%= txt_segundo_apellido.ClientID %>").focus();
                            return false;
                        }
                        if (!/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/.test(segundoApellido)) {
                            alert("El campo Segundo Apellido solo puede contener letras y espacios, sin números ni símbolos.");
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

                <asp:Button ID="btn_registrarse" runat="server" Text="Registrarse" CssClass="login-btn" OnClick="btn_registrarse_Click" OnClientClick="return validarCampos();" />


                <div id="LabelResultado">

                    <asp:Label ID="lbl_result" runat="server" Text=""></asp:Label>


                </div>

            </div>
        </div>


    </form>
</body>
</html>
