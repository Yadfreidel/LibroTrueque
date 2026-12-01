<%@ Page Title="Inicio · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LibroTrueque._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero">
        <h1>Intercambia los libros escolares que ya no usas</h1>
        <p>
            En LibroTrueque los padres cambian libros escolares entre sí: subes los libros que tienes,
            buscas el que necesitas y propones un trueque. ¡Sin gastar dinero!
        </p>

        <asp:PlaceHolder ID="phAccionesInvitado" runat="server">
            <div class="acciones">
                <a runat="server" href="~/Account/Registro.aspx" class="boton boton-acento">Crear mi cuenta</a>
                <a runat="server" href="~/Account/Login.aspx" class="boton boton-secundario">Ya tengo cuenta</a>
            </div>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="phAccionesUsuario" runat="server">
            <div class="acciones">
                <a runat="server" href="~/Libros/Catalogo.aspx" class="boton boton-acento">Buscar en el catálogo</a>
                <a runat="server" href="~/Libros/LibroForm.aspx" class="boton boton-secundario">Agregar un libro</a>
            </div>
        </asp:PlaceHolder>
    </section>

    <h2>¿Cómo funciona?</h2>
    <div class="pasos">
        <div class="tarjeta">
            <span class="paso-numero">1</span>
            <h3>Sube tus libros</h3>
            <p>Agrega los libros que tienes disponibles y anota los que necesitas para este año escolar.</p>
        </div>
        <div class="tarjeta">
            <span class="paso-numero">2</span>
            <h3>Busca y propone</h3>
            <p>Busca en el catálogo por título o grado y ofrece uno de tus libros a cambio.</p>
        </div>
        <div class="tarjeta">
            <span class="paso-numero">3</span>
            <h3>Acuerden el cambio</h3>
            <p>Si el otro padre acepta, ambos verán el teléfono del otro para coordinar la entrega.</p>
        </div>
    </div>
</asp:Content>
