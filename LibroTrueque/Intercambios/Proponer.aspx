<%@ Page Title="Proponer intercambio · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Proponer.aspx.cs" Inherits="LibroTrueque.Intercambios.Proponer" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Proponer intercambio</h1>

    <div class="tarjeta formulario formulario-ancho">
        <h2>Tú pides</h2>
        <%-- Mode="Encode": el Literal codifica el texto en HTML (protege contra XSS) --%>
        <h3><asp:Literal ID="litTitulo" runat="server" Mode="Encode" /></h3>
        <ul class="tarjeta-datos">
            <li><strong>Materia:</strong> <asp:Literal ID="litMateria" runat="server" Mode="Encode" /></li>
            <li><strong>Grado:</strong> <asp:Literal ID="litGrado" runat="server" Mode="Encode" /></li>
            <li><strong>Editorial:</strong> <asp:Literal ID="litEditorial" runat="server" Mode="Encode" /></li>
            <li><strong>Estado físico:</strong> <asp:Literal ID="litEstado" runat="server" Mode="Encode" /></li>
            <li><strong>Lo ofrece:</strong> <asp:Literal ID="litDueno" runat="server" Mode="Encode" /></li>
        </ul>
    </div>

    <div class="tarjeta formulario formulario-ancho">
        <h2>Tú ofreces a cambio</h2>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlMiLibro" Text="Elige uno de tus libros disponibles" />
            <asp:DropDownList ID="ddlMiLibro" runat="server" />
            <asp:RequiredFieldValidator ID="rfvMiLibro" runat="server" ControlToValidate="ddlMiLibro" InitialValue=""
                ErrorMessage="Elige el libro que ofreces." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Proponer" />
        </div>
        <p class="texto-suave">El otro padre verá tu propuesta en "Mis intercambios". Si la acepta, ambos verán el teléfono del otro.</p>

        <div class="acciones">
            <asp:Button ID="btnProponer" runat="server" Text="Enviar propuesta" CssClass="boton boton-primario"
                ValidationGroup="Proponer" OnClick="btnProponer_Click" />
            <a runat="server" href="~/Libros/Catalogo.aspx" class="boton boton-secundario">Volver al catálogo</a>
        </div>
    </div>
</asp:Content>
