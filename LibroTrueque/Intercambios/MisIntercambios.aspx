<%@ Page Title="Mis intercambios · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisIntercambios.aspx.cs" Inherits="LibroTrueque.Intercambios.MisIntercambios" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Mis intercambios</h1>

    <nav class="navegacion-secciones" aria-label="Secciones">
        <a href="#recibidas" class="boton boton-secundario boton-pequeno">
            Recibidas <asp:Literal ID="litPendientesRecibidas" runat="server" />
        </a>
        <a href="#enviadas" class="boton boton-secundario boton-pequeno">Enviadas</a>
    </nav>

    <%-- ============ PROPUESTAS RECIBIDAS (piden un libro mío) ============ --%>
    <section id="recibidas" class="seccion">
        <h2>Propuestas recibidas</h2>
        <div class="grid-tarjetas">
            <asp:Repeater ID="rptRecibidas" runat="server" OnItemCommand="rptRecibidas_ItemCommand">
                <ItemTemplate>
                    <div class="tarjeta">
                        <p>
                            <span class="badge badge-<%#: Eval("Estado").ToString().ToLower() %>"><%#: Eval("Estado") %></span>
                            <span class="texto-suave">· <%#: Eval("Fecha", "{0:dd/MM/yyyy}") %></span>
                        </p>
                        <h3><%#: Eval("NombreOtroPadre") %> te propone:</h3>
                        <div class="trueque">
                            <div><span class="texto-suave">Te ofrece</span><br /><strong><%#: Eval("TituloOfrecido") %></strong></div>
                            <div class="trueque-flecha" aria-hidden="true">⇄</div>
                            <div><span class="texto-suave">A cambio de tu libro</span><br /><strong><%#: Eval("TituloSolicitado") %></strong></div>
                        </div>

                        <%-- El teléfono solo llega desde la BD si el intercambio está Aceptado --%>
                        <asp:PlaceHolder runat="server" Visible='<%# Eval("TelefonoOtroPadre") != null %>'>
                            <div class="contacto">
                                <strong>¡Intercambio acordado!</strong> Contacta a <%#: Eval("NombreOtroPadre") %> al
                                <a href="tel:<%#: Eval("TelefonoOtroPadre") %>"><%#: Eval("TelefonoOtroPadre") %></a>
                                <br /><span class="badge badge-intercambiado">Libros intercambiados</span>
                            </div>
                        </asp:PlaceHolder>

                        <asp:PlaceHolder runat="server" Visible='<%# (string)Eval("Estado") == "Pendiente" %>'>
                            <div class="acciones">
                                <asp:Button runat="server" Text="Aceptar" CssClass="boton boton-exito"
                                    CommandName="Aceptar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                                    OnClientClick="return confirm('¿Aceptar este intercambio? Ambos libros quedarán como intercambiados y se compartirán los teléfonos.');" />
                                <asp:Button runat="server" Text="Rechazar" CssClass="boton boton-peligro"
                                    CommandName="Rechazar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                                    OnClientClick="return confirm('¿Rechazar esta propuesta?');" />
                            </div>
                        </asp:PlaceHolder>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <asp:PlaceHolder ID="phRecibidasVacio" runat="server" Visible="false">
            <div class="estado-vacio">
                <p>Todavía nadie te ha propuesto un intercambio. Asegúrate de tener tus libros publicados.</p>
                <a runat="server" href="~/Libros/MisLibros.aspx" class="boton boton-secundario">Ver mis libros</a>
            </div>
        </asp:PlaceHolder>
    </section>

    <%-- ============ PROPUESTAS ENVIADAS (las hice yo) ============ --%>
    <section id="enviadas" class="seccion">
        <h2>Propuestas enviadas</h2>
        <div class="grid-tarjetas">
            <asp:Repeater ID="rptEnviadas" runat="server" OnItemCommand="rptEnviadas_ItemCommand">
                <ItemTemplate>
                    <div class="tarjeta">
                        <p>
                            <span class="badge badge-<%#: Eval("Estado").ToString().ToLower() %>"><%#: Eval("Estado") %></span>
                            <span class="texto-suave">· <%#: Eval("Fecha", "{0:dd/MM/yyyy}") %></span>
                        </p>
                        <h3>Propuesta a <%#: Eval("NombreOtroPadre") %>:</h3>
                        <div class="trueque">
                            <div><span class="texto-suave">Ofreciste</span><br /><strong><%#: Eval("TituloOfrecido") %></strong></div>
                            <div class="trueque-flecha" aria-hidden="true">⇄</div>
                            <div><span class="texto-suave">Por su libro</span><br /><strong><%#: Eval("TituloSolicitado") %></strong></div>
                        </div>

                        <asp:PlaceHolder runat="server" Visible='<%# Eval("TelefonoOtroPadre") != null %>'>
                            <div class="contacto">
                                <strong>¡Intercambio acordado!</strong> Contacta a <%#: Eval("NombreOtroPadre") %> al
                                <a href="tel:<%#: Eval("TelefonoOtroPadre") %>"><%#: Eval("TelefonoOtroPadre") %></a>
                                <br /><span class="badge badge-intercambiado">Libros intercambiados</span>
                            </div>
                        </asp:PlaceHolder>

                        <asp:PlaceHolder runat="server" Visible='<%# (string)Eval("Estado") == "Pendiente" %>'>
                            <p class="texto-suave">Esperando respuesta...</p>
                            <div class="acciones">
                                <asp:Button runat="server" Text="Cancelar propuesta" CssClass="boton boton-peligro boton-pequeno"
                                    CommandName="Cancelar" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                                    OnClientClick="return confirm('¿Cancelar esta propuesta?');" />
                            </div>
                        </asp:PlaceHolder>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <asp:PlaceHolder ID="phEnviadasVacio" runat="server" Visible="false">
            <div class="estado-vacio">
                <p>Aún no has propuesto intercambios. Busca en el catálogo el libro que necesitas.</p>
                <a runat="server" href="~/Libros/Catalogo.aspx" class="boton boton-primario">Ir al catálogo</a>
            </div>
        </asp:PlaceHolder>
    </section>
</asp:Content>
