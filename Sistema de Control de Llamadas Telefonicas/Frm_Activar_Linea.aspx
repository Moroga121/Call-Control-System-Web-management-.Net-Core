<%@ Page Title="" Language="C#" MasterPageFile="~/Master_Page.Master" AutoEventWireup="true" CodeBehind="Frm_Activar_Linea.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Formulario_web12" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="css/Nueva_Linea_Style.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="formulario-lineas">

        <div id="Titulo">

            <h1>Activar Lineas</h1>

        </div>

        <div id="Numero">

            <asp:Label ID="lbl_numer" runat="server" Text="Número de Teléfono"></asp:Label>
            <asp:TextBox ID="txt_numero" Placeholder="Número de Teléfono" runat="server" Enabled="False"></asp:TextBox>

        </div>


        <div id="ID_Tar">

            <asp:Label ID="lbl_id_tar" runat="server" Text="Identificador Tarjeta"></asp:Label>
            <asp:TextBox ID="txt_identificador_tarjeta" Placeholder="ID Tarjeta" runat="server" Enabled="False"></asp:TextBox>

        </div>

        <div id="ID_Tel">

            <asp:Label ID="lbl_tel" runat="server" Text="Identificador Teléfono"></asp:Label>
            <asp:TextBox ID="txt_ID_Tel" runat="server" Placeholder="ID Teléfono" Enabled="False"></asp:TextBox>

        </div>

        <div id="Tipo_Linea">

            <asp:Label ID="lbl_tipo_linea" runat="server" Text="Tipo de Linea"></asp:Label>
            <asp:TextBox ID="txt_tipo_linea" Placeholder="Tipo de Linea" runat="server" Enabled="False"></asp:TextBox>


        </div>

        <div id="ID_Cliente">

            <asp:Label ID="lbl_id_cliente" runat="server" Text="Cédula"></asp:Label>
            <asp:TextBox ID="txt_ID_cliente" PLaceholder="Ingrese la Cédula a Asignar" runat="server"></asp:TextBox>

        </div>

        <script type="text/javascript">
            function validarCedula() {
                var ID_Cliente = document.getElementById("<%= txt_ID_cliente.ClientID %>").value.trim();

                // Validar que no esté vacía
                if (ID_Cliente === "") {
                    alert("La Cédula no puede estar vacía.");
                    return false;
                }

                // Validar que tenga exactamente 9 caracteres
                if (ID_Cliente.length !== 9) {
                    alert("La Cédula debe tener exactamente 9 caracteres.");
                    return false;
                }

                // Validar que solo contenga números
                var regex = /^[0-9]+$/;
                if (!regex.test(ID_Cliente)) {
                    alert("La Cédula solo puede contener números (sin letras ni caracteres especiales).");
                    return false;
                }

                return true;
            }
        </script>

        <div id="Botón">

            <asp:Button ID="btn_activar" runat="server" Text="Activar Línea" OnClick="btn_activar_Click" OnClientClick="return validarCedula();" />

        </div>



    </div>


    <asp:GridView ID="gvLineas" runat="server"
        CssClass="tabla-lineas"
        AutoGenerateColumns="false"
        EmptyDataText="No hay lineas para mostrar"
        AutoGenerateSelectButton="True"
        DataKeyNames="Num_Tel,ID_Tarjeta,ID_Telefono,Tipo_Plan"
        OnSelectedIndexChanged="gvLineas_SelectedIndexChanged">
        <Columns>
            <asp:BoundField DataField="Num_Tel" HeaderText="Numero" />
            <asp:BoundField DataField="ID_Tarjeta" HeaderText="Identificador" />
            <asp:BoundField DataField="ID_Telefono" HeaderText="Telefono" />
            <asp:BoundField DataField="Tipo_Plan" HeaderText="Servicio" />
        </Columns>
    </asp:GridView>

    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>

</asp:Content>
