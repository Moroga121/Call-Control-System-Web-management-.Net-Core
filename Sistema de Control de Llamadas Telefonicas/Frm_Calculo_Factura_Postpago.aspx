<%@ Page Title="" Language="C#" MasterPageFile="~/Master_Page.Master" AutoEventWireup="true" CodeBehind="Frm_Calculo_Factura_Postpago.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Formulario_web14" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="css/Calculo_Factura_Style.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="formulario-lineas">

    <div id="Titulo">

        <h1>Calculo de Planes </h1>

    </div>


    <div id="Fecha_Calculo">

        <asp:Label ID="lbl_fecha_cal" runat="server" Text="Fecha del Cálculo"></asp:Label>
        <asp:Calendar ID="cld_fecha_calculo" runat="server"></asp:Calendar>

    </div>

    <div id="Fecha_Maxima">

        <asp:Label ID="lbl_fecha_maxima" runat="server" Text="Fecha Máxima de Pago"></asp:Label>
        <asp:Calendar ID="cld_fecha_maxima" runat="server"></asp:Calendar>


    </div>


    <div id="Botón">

        <asp:Button ID="btn_calcular" runat="server" Text="Realizar Cálculo" OnClick="btn_calcular_Click"/>

    </div>



</div>


<asp:GridView ID="gv_planes" runat="server"
    CssClass="tabla-lineas"
    AutoGenerateColumns="false"
    EmptyDataText="No hay lineas para mostrar"
    DataKeyNames="Num_Tel,Tipo_Plan">
    <Columns>
        
        <asp:BoundField DataField="Num_Tel" HeaderText="Numero" />
        <asp:BoundField DataField="Tipo_Plan" HeaderText="Tipo_Plan" />
        <asp:BoundField DataField="Saldo" HeaderText="Saldo" />
        <asp:BoundField DataField="Fecha_Vencimiento" HeaderText="Fecha_Vencimiento" />
        <asp:BoundField DataField="Nombre_Plan" HeaderText="Nombre Plan" />
        <asp:BoundField DataField="Tarifa_Plan" HeaderText="Tarifa Plan" />
    </Columns>
</asp:GridView>

<asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>

</asp:Content>
