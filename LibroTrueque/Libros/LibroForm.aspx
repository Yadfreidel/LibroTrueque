<%@ Page Title="Libro · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LibroForm.aspx.cs" Inherits="LibroTrueque.Libros.LibroForm" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta formulario">
        <h1><asp:Literal ID="litTituloPagina" runat="server" Text="Agregar libro" /></h1>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtTitulo" Text="Título" />
            <asp:TextBox ID="txtTitulo" runat="server" MaxLength="150" placeholder="Ej.: Matemática 3" />
            <asp:RequiredFieldValidator ID="rfvTitulo" runat="server" ControlToValidate="txtTitulo"
                ErrorMessage="Escribe el título del libro." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Libro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtMateria" Text="Materia" />
            <%-- list="materias" muestra sugerencias, pero se puede escribir otra materia --%>
            <asp:TextBox ID="txtMateria" runat="server" MaxLength="60" list="materias" placeholder="Ej.: Matemática" />
            <datalist id="materias">
                <asp:Repeater ID="rptMaterias" runat="server">
                    <ItemTemplate><option value="<%#: Container.DataItem %>"></option></ItemTemplate>
                </asp:Repeater>
            </datalist>
            <asp:RequiredFieldValidator ID="rfvMateria" runat="server" ControlToValidate="txtMateria"
                ErrorMessage="Escribe la materia." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Libro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlGrado" Text="Grado" />
            <asp:DropDownList ID="ddlGrado" runat="server" />
            <asp:RequiredFieldValidator ID="rfvGrado" runat="server" ControlToValidate="ddlGrado" InitialValue=""
                ErrorMessage="Selecciona el grado." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Libro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtEditorial" Text="Editorial" />
            <asp:TextBox ID="txtEditorial" runat="server" MaxLength="80" placeholder="Ej.: Santillana" />
            <asp:RequiredFieldValidator ID="rfvEditorial" runat="server" ControlToValidate="txtEditorial"
                ErrorMessage="Escribe la editorial." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Libro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlEstado" Text="Estado físico" />
            <asp:DropDownList ID="ddlEstado" runat="server" />
            <asp:RequiredFieldValidator ID="rfvEstado" runat="server" ControlToValidate="ddlEstado" InitialValue=""
                ErrorMessage="Selecciona el estado físico." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Libro" />
        </div>

        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar libro" CssClass="boton boton-primario"
                ValidationGroup="Libro" OnClick="btnGuardar_Click" />
            <a runat="server" href="~/Libros/MisLibros.aspx" class="boton boton-secundario">Cancelar</a>
        </div>
    </div>
</asp:Content>
