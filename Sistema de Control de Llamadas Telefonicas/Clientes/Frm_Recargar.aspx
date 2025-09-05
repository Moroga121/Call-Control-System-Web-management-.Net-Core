<%@ Page Title="" Language="C#" MasterPageFile="~/Master_Page.Master" AutoEventWireup="true" CodeBehind="Frm_Recargar.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Formulario_web18" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="../css/Recargar_Style.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="formulario-lineas">

        <div id="Titulo">

            <h1>Recarga de Saldo </h1>

        </div>

        <div id="Numero_Telefono">

            <asp:Label ID="lbl_numero" runat="server" Text="Número de Teléfono"></asp:Label>
            <asp:TextBox ID="txt_numero" runat="server" PLaceholder="Número de Teléfono"></asp:TextBox>

        </div>

        <div id="Numero_Tarjeta">

            <asp:Label ID="lbl_numero_tarjeta" runat="server" Text="Número de Tarjeta"></asp:Label>
            <asp:TextBox ID="txt_numero_tarjeta" runat="server" PLaceholder="Número de Tarjeta"></asp:TextBox>

        </div>

        <div id="Nombre_Dueño">

            <asp:Label ID="lbl_nombre_dueño" runat="server" Text="Nombre del Títular"></asp:Label>
            <asp:TextBox ID="txt_nombre_dueño" runat="server" PLaceholder="Nombre del Títular"></asp:TextBox>

        </div>

        <div id="Fecha_Vencimiento">

            <asp:Label ID="lbl_fecha_vencimiento" runat="server" Text="Fecha de Vencimineto Tarjeta"></asp:Label>
            <div style="display: flex; gap: 10px; align-items: center;">
                <input type="text" id="mes" name="mes" placeholder="MM" maxlength="2"
                    pattern="(0[1-9]|1[0-2])" required
                    title="Ingrese un mes válido (01 a 12)">
                /
    <input type="text" id="anio" name="anio" placeholder="YY" maxlength="2"
        pattern="[0-9]{2}" required
        title="Ingrese los dos últimos dígitos del año">
            </div>


        </div>

        <div id="Codigo_Seguridad">

            <asp:Label ID="lbl_codigo_seguridad" runat="server" Text="Código CVV"></asp:Label>
            <asp:TextBox ID="txt_codigo_seguridad" runat="server" PLaceholder="Código CVV"></asp:TextBox>

        </div>

        <div id="Monto_Recarga">

            <asp:Label ID="lbl_monto_recarga" runat="server" Text="Monto a Recargar"></asp:Label>
            <asp:TextBox ID="txt_monto_recarga" runat="server" PLaceholder="Monto a Recargar"></asp:TextBox>

        </div>


        <div id="Botón">

            <asp:Button ID="btn_recarga" runat="server" Text="Recargar" OnClick="btn_recarga_Click" OnClientClick="return validarCampos();"/>

        </div>



    </div>

 <script type="text/javascript">
     document.addEventListener("DOMContentLoaded", function () {
         var inputTarjeta = document.getElementById("<%= txt_numero_tarjeta.ClientID %>");

         inputTarjeta.addEventListener("input", function (e) {
             var valor = e.target.value.replace(/\s+/g, "");

             valor = valor.substring(0, 16);

             var formateado = valor.replace(/(\d{4})(?=\d)/g, "$1 ");

             e.target.value = formateado;
         });
     });
     function validarCampos() {
         var tarjeta = document.getElementById("<%= txt_numero_tarjeta.ClientID %>").value.trim();
        var nombre = document.getElementById("<%= txt_nombre_dueño.ClientID %>").value.trim();
        var mes = document.getElementById("mes").value.trim();
        var anio = document.getElementById("anio").value.trim();
        var cvv = document.getElementById("<%= txt_codigo_seguridad.ClientID %>").value.trim();
        var monto = document.getElementById("<%= txt_monto_recarga.ClientID %>").value.trim();

         var regexTarjeta = /^(\d{4}\s\d{4}\s\d{4}\s\d{4})$/;
         if (!regexTarjeta.test(tarjeta)) {
             alert("El número de tarjeta debe contener 16 dígitos en grupos de 4 (ejemplo: 1234 5678 9012 3456).");
             return false;
         }

         if (nombre.length < 3) {
             alert("Debe ingresar el nombre completo del dueño de la tarjeta.");
             return false;
         }

         if (!/^\d{2}$/.test(mes) || !/^\d{2}$/.test(anio)) {
             alert("El mes y el año deben ser de 2 dígitos.");
             return false;
         }

         var mesNum = parseInt(mes, 10);
         var anioNum = parseInt("20" + anio, 10);

         if (mesNum < 1 || mesNum > 12) {
             alert("El mes debe estar entre 01 y 12.");
             return false;
         }

         var hoy = new Date();
         var mesActual = hoy.getMonth() + 1;
         var anioActual = hoy.getFullYear();

         if (anioNum < anioActual || (anioNum === anioActual && mesNum < mesActual)) {
             alert("La tarjeta está vencida.");
             return false;
         }

         // 4. Validar CVV (3 dígitos)
         if (!/^\d{3}$/.test(cvv)) {
             alert("El código de seguridad (CVV) debe tener 3 dígitos.");
             return false;
         }

         // 5. Validar monto (positivo, entero y sin decimales)
         if (!/^\d+$/.test(monto) || parseInt(monto, 10) <= 0) {
             alert("El monto debe ser un número válido, positivo y sin decimales.");
             return false;
         }

         return true; // Todo válido
     }
</script>

    <asp:GridView ID="gv_lineas_prepago" runat="server"
        CssClass="tabla-lineas"
        AutoGenerateColumns="false"
        EmptyDataText="No hay lineas para mostrar">
        <Columns>
            <asp:BoundField DataField="Num_Tel" HeaderText="Numero" />
            <asp:BoundField DataField="Saldo" HeaderText="Saldo" />
        </Columns>
    </asp:GridView>


    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>


</asp:Content>
