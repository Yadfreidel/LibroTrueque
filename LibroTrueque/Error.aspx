<%@ Page Title="Ups · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="LibroTrueque.ErrorPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="estado-vacio">
        <h1><asp:Label ID="lblTitulo" runat="server" Text="Algo salió mal" /></h1>
        <p><asp:Label ID="lblMensaje" runat="server" Text="Ocurrió un problema inesperado. Intenta de nuevo en unos minutos." /></p>
        <a runat="server" href="~/Default.aspx" class="boton boton-primario">Volver al inicio</a>
    </div>
</asp:Content>
