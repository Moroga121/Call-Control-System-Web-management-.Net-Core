<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Login.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Frm_Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="css/Login_Style.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div>


            <div class="container">
            <!-- Lado Izquierdo -->
            <div class="welcome-section">
                <h2>Hola, Bienvenido!</h2>
                <p>Usted no tiene una Cuenta?</p>
                <asp:Button ID="btnRegister" runat="server" Text="Registrarse" CssClass="register-btn" OnClick="btnRegister_Click" />
            </div>

            <!-- Lado Derecho -->
            <div class="login-section">
                <h2>Iniciar Sesión</h2>

                <asp:TextBox ID="txt_nombre_usuario" runat="server" placeholder="Username" CssClass="input-box"></asp:TextBox>
                <span class="icon">&#128100;</span>

                <asp:TextBox ID="txt_contraseña" runat="server" TextMode="Password" placeholder="Password" CssClass="input-box"></asp:TextBox>
                <span class="icon">&#128274;</span>


                <a href="#" class="forgot-link">Olvidó su Contraseña?</a>

                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="login-btn" OnClick="btnLogin_Click" />

                <p class="or-text">o inicie sesión con estas plataformas</p>
                <div class="social-login">
                    <a href="#"><img src="https://cdn.jsdelivr.net/gh/simple-icons/simple-icons/icons/google.svg" alt="Google" /></a>
                    <a href="#"><img src="https://cdn.jsdelivr.net/gh/simple-icons/simple-icons/icons/facebook.svg" alt="Facebook" /></a>
                     </div>

                <div>

                    <asp:Label ID="lbl_result" runat="server" Text=""></asp:Label>


                </div>

            </div>
        </div>



        </div>
    </form>
</body>
</html>
