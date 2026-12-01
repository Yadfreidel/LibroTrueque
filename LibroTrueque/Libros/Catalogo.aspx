<%@ Page Title="Catálogo · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs" Inherits="LibroTrueque.Libros.Catalogo" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Catálogo de libros</h1>
    <p class="texto-suave">Libros disponibles de otros padres. Busca por título, por grado o por ambos.</p>

    <%-- DefaultButton: al presionar Enter en el buscador se ejecuta "Buscar" --%>
    <asp:Panel ID="pnlFiltros" runat="server" DefaultButton="btnBuscar" CssClass="tarjeta">
        <div class="filtros">
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtBuscar" Text="Título" />
                <asp:TextBox ID="txtBuscar" runat="server" TextMode="Search" MaxLength="150" placeholder="Ej.: Matemática" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="ddlGrado" Text="Grado" />
                <asp:DropDownList ID="ddlGrado" runat="server" />
            </div>
            <div class="campo acciones">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton boton-primario" OnClick="btnBuscar_Click" />
                <a runat="server" href="~/Libros/Catalogo.aspx" class="boton boton-secundario">Limpiar</a>
            </div>
        </div>
    </asp:Panel>

    <%-- Aviso si no tengo libros para ofrecer --%>
    <asp:PlaceHolder ID="phSinLibrosPropios" runat="server" Visible="false">
        <div class="alerta alerta-aviso">
            Para proponer un intercambio primero necesitas tener al menos un libro disponible.
            <a runat="server" href="~/Libros/LibroForm.aspx">Agrega tu primer libro</a>.
        </div>
    </asp:PlaceHolder>

    <p><asp:Literal ID="litResultados" runat="server" /></p>

    <div class="grid-tarjetas">
        <asp:Repeater ID="rptCatalogo" runat="server">
            <ItemTemplate>
                <div class="tarjeta <%# (bool)Eval("Coincide") ? "tarjeta-resaltada" : "" %>">
                    <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("Coincide") %>'>
                        <p><span class="badge badge-coincide">✔ Coincide con lo que necesitas</span></p>
                    </asp:PlaceHolder>
                    <h3><%#: Eval("Titulo") %></h3>
                    <ul class="tarjeta-datos">
                        <li><strong>Materia:</strong> <%#: Eval("Materia") %></li>
                        <li><strong>Grado:</strong> <%#: Eval("Grado") %></li>
                        <li><strong>Editorial:</strong> <%#: Eval("Editorial") %></li>
                        <li><strong>Estado:</strong>
                            <span class="badge badge-<%#: Eval("EstadoFisico").ToString().ToLower() %>"><%#: Eval("EstadoFisico") %></span>
                        </li>
                        <%-- Solo el nombre: el teléfono NO se muestra en el catálogo --%>
                        <li><strong>Lo ofrece:</strong> <%#: Eval("NombreDueno") %></li>
                    </ul>
                    <div class="acciones">
                        <asp:HyperLink runat="server" Text="Proponer intercambio" CssClass="boton boton-acento"
                            NavigateUrl='<%# "~/Intercambios/Proponer.aspx?libroId=" + Eval("Id") %>'
                            Visible='<%# TengoLibrosDisponibles %>' />
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:PlaceHolder ID="phVacio" runat="server" Visible="false">
        <div class="estado-vacio">
            <p>No encontramos libros con esos filtros. Prueba con otro título o grado.</p>
            <a runat="server" href="~/Libros/Catalogo.aspx" class="boton boton-secundario">Ver todo el catálogo</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>
