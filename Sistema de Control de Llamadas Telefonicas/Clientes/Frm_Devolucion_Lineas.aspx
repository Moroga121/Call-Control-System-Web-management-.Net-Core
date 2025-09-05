<%@ Page Title="" Language="C#" MasterPageFile="~/Master_Page.Master" AutoEventWireup="true" CodeBehind="Frm_Devolucion_Lineas.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Formulario_web19" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="../css/Mostrar_Lineas_Style.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1>Devolución de Lineas</h1>

        <h1>Lineas Prepago</h1>

    <asp:GridView ID="gv_lineas_prepago" runat="server"
        CssClass="tabla-lineas"
        AutoGenerateColumns="false"
        EmptyDataText="No hay lineas para mostrar" DataKeyNames="Num_Tel" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_lineas_prepago_SelectedIndexChanged" OnRowDataBound="gv_lineas_prepago_RowDataBound">
        <Columns>
            <asp:BoundField DataField="Num_Tel" HeaderText="Numero" />
            <asp:BoundField DataField="Saldo" HeaderText="Saldo" />
        </Columns>
    </asp:GridView>

    <h1>Lineas Postpago</h1>

        <asp:GridView ID="gv_lineas_postpago" runat="server"
    CssClass="tabla-lineas"
    AutoGenerateColumns="false"
    EmptyDataText="No hay lineas para mostrar" DataKeyNames="Num_Tel" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_lineas_postpago_SelectedIndexChanged" OnRowDataBound="gv_lineas_postpago_RowDataBound">

    <Columns>
        <asp:BoundField DataField="Num_Tel" HeaderText="Numero" />
        <asp:BoundField DataField="Tarifa_Plan" HeaderText="Tarifa_Plan" />
    </Columns>
</asp:GridView>



    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>


</asp:Content>
