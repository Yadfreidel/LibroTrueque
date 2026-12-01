<%@ Page Title="Libros que necesito · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Necesito.aspx.cs" Inherits="LibroTrueque.Libros.Necesito" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Libros que necesito</h1>

    <div class="tarjeta formulario">
        <h2>Agregar un libro que busco</h2>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtTitulo" Text="Título" />
            <asp:TextBox ID="txtTitulo" runat="server" MaxLength="150" placeholder="Ej.: Lengua Española 4" />
            <asp:RequiredFieldValidator ID="rfvTitulo" runat="server" ControlToValidate="txtTitulo"
                ErrorMessage="Escribe el título." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Necesito" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtMateria" Text="Materia" />
            <asp:TextBox ID="txtMateria" runat="server" MaxLength="60" list="materias" placeholder="Ej.: Lengua Española" />
            <datalist id="materias">
                <asp:Repeater ID="rptMaterias" runat="server">
                    <ItemTemplate><option value="<%#: Container.DataItem %>"></option></ItemTemplate>
                </asp:Repeater>
            </datalist>
            <asp:RequiredFieldValidator ID="rfvMateria" runat="server" ControlToValidate="txtMateria"
                ErrorMessage="Escribe la materia." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Necesito" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="ddlGrado" Text="Grado" />
            <asp:DropDownList ID="ddlGrado" runat="server" />
            <asp:RequiredFieldValidator ID="rfvGrado" runat="server" ControlToValidate="ddlGrado" InitialValue=""
                ErrorMessage="Selecciona el grado." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Necesito" />
        </div>

        <asp:Button ID="btnAgregar" runat="server" Text="Agregar a mi lista" CssClass="boton boton-primario"
            ValidationGroup="Necesito" OnClick="btnAgregar_Click" />
    </div>

    <h2>Mi lista</h2>
    <asp:Repeater ID="rptNecesitados" runat="server" OnItemCommand="rptNecesitados_ItemCommand">
        <HeaderTemplate>
            <table class="tabla-responsive">
                <thead>
                    <tr>
                        <th>Título</th>
                        <th>Materia</th>
                        <th>Grado</th>
                        <th><span class="sr-only">Acciones</span></th>
                    </tr>
                </thead>
                <tbody>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td data-label="Título"><strong><%#: Eval("Titulo") %></strong></td>
                <td data-label="Materia"><%#: Eval("Materia") %></td>
                <td data-label="Grado"><%#: Eval("Grado") %></td>
                <td class="celda-acciones">
                    <%-- Lleva al catálogo ya filtrado por este título --%>
                    <asp:HyperLink runat="server" Text="Buscar en catálogo" CssClass="boton boton-secundario boton-pequeno"
                        NavigateUrl='<%# "~/Libros/Catalogo.aspx?titulo=" + HttpUtility.UrlEncode(Eval("Titulo").ToString()) %>' />
                    <asp:Button runat="server" Text="Eliminar" CssClass="boton boton-peligro boton-pequeno"
                        CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                        OnClientClick="return confirm('¿Quitar este libro de tu lista?');" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
                </tbody>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <asp:PlaceHolder ID="phVacio" runat="server" Visible="false">
        <div class="estado-vacio">
            <p>Tu lista está vacía. Agrega arriba los libros que necesitas y te avisaremos en el catálogo cuando alguien los tenga.</p>
        </div>
    </asp:PlaceHolder>
</asp:Content>
