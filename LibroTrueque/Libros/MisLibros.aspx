<%@ Page Title="Mis libros · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisLibros.aspx.cs" Inherits="LibroTrueque.Libros.MisLibros" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="encabezado-pagina">
        <h1>Mis libros</h1>
        <a runat="server" href="~/Libros/LibroForm.aspx" class="boton boton-primario">+ Agregar libro</a>
    </div>

    <%-- <%#: ... %> escribe el valor CODIFICADO en HTML (protege contra XSS). --%>
    <asp:Repeater ID="rptLibros" runat="server" OnItemCommand="rptLibros_ItemCommand">
        <HeaderTemplate>
            <table class="tabla-responsive">
                <thead>
                    <tr>
                        <th>Título</th>
                        <th>Materia</th>
                        <th>Grado</th>
                        <th>Editorial</th>
                        <th>Estado físico</th>
                        <th>Situación</th>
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
                <td data-label="Editorial"><%#: Eval("Editorial") %></td>
                <td data-label="Estado físico">
                    <span class="badge badge-<%#: Eval("EstadoFisico").ToString().ToLower() %>"><%#: Eval("EstadoFisico") %></span>
                </td>
                <td data-label="Situación">
                    <span class="badge <%# (bool)Eval("Disponible") ? "badge-disponible" : "badge-intercambiado" %>">
                        <%# (bool)Eval("Disponible") ? "Disponible" : "Intercambiado" %>
                    </span>
                    <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("TienePendientes") %>'>
                        <span class="badge badge-pendiente">Con propuestas</span>
                    </asp:PlaceHolder>
                </td>
                <td class="celda-acciones">
                    <%-- Un libro intercambiado ya no se puede editar ni eliminar --%>
                    <asp:HyperLink runat="server" Text="Editar" CssClass="boton boton-secundario boton-pequeno"
                        NavigateUrl='<%# "~/Libros/LibroForm.aspx?id=" + Eval("Id") %>'
                        Visible='<%# (bool)Eval("Disponible") %>' />
                    <asp:Button runat="server" Text="Eliminar" CssClass="boton boton-peligro boton-pequeno"
                        CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                        OnClientClick="return confirm('¿Seguro que quieres eliminar este libro? Esta acción no se puede deshacer.');"
                        Visible='<%# (bool)Eval("Disponible") %>' />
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
            <p>Aún no tienes libros. ¡Agrega el primero!</p>
            <a runat="server" href="~/Libros/LibroForm.aspx" class="boton boton-primario">+ Agregar libro</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>
