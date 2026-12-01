<%@ Page Title="Iniciar sesión · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LibroTrueque.Account.Login" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta formulario">
        <h1>Iniciar sesión</h1>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtCorreo" Text="Correo electrónico" />
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="150" autocomplete="email" />
            <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo"
                ErrorMessage="Escribe tu correo." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Login" />
            <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo"
                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                ErrorMessage="El correo no es válido." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Login" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtContrasena" Text="Contraseña" />
            <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" MaxLength="100" autocomplete="current-password" />
            <asp:RequiredFieldValidator ID="rfvContrasena" runat="server" ControlToValidate="txtContrasena"
                ErrorMessage="Escribe tu contraseña." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Login" />
        </div>

        <div class="acciones">
            <asp:Button ID="btnEntrar" runat="server" Text="Entrar" CssClass="boton boton-primario"
                ValidationGroup="Login" OnClick="btnEntrar_Click" />
        </div>
        <p>¿No tienes cuenta? <a runat="server" href="~/Account/Registro.aspx">Regístrate aquí</a></p>
    </div>
</asp:Content>
