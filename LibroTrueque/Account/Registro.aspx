<%@ Page Title="Crear cuenta · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="LibroTrueque.Account.Registro" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta formulario">
        <h1>Crear cuenta</h1>
        <p class="texto-suave">Regístrate para subir tus libros y proponer intercambios.</p>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtNombre" Text="Nombre completo" />
            <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" autocomplete="name" />
            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                ErrorMessage="Escribe tu nombre." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtCorreo" Text="Correo electrónico" />
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="150" autocomplete="email" />
            <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo"
                ErrorMessage="Escribe tu correo." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
            <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo"
                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                ErrorMessage="El correo no es válido (ejemplo: nombre@correo.com)." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtTelefono" Text="Teléfono" />
            <asp:TextBox ID="txtTelefono" runat="server" TextMode="Phone" MaxLength="12" autocomplete="tel" placeholder="809-555-1234" />
            <span class="ayuda">Solo lo verá el otro padre cuando acepten un intercambio.</span>
            <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txtTelefono"
                ErrorMessage="Escribe tu teléfono." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
            <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono"
                ValidationExpression="^(809|829|849)-?\d{3}-?\d{4}$"
                ErrorMessage="Usa un teléfono dominicano: 809, 829 u 849 y 7 dígitos (ej.: 809-555-1234)." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtContrasena" Text="Contraseña" />
            <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <span class="ayuda">Mínimo 8 caracteres.</span>
            <asp:RequiredFieldValidator ID="rfvContrasena" runat="server" ControlToValidate="txtContrasena"
                ErrorMessage="Escribe una contraseña." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
            <asp:RegularExpressionValidator ID="revContrasena" runat="server" ControlToValidate="txtContrasena"
                ValidationExpression="^[\s\S]{8,100}$"
                ErrorMessage="La contraseña debe tener al menos 8 caracteres." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
        </div>

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtConfirmar" Text="Confirmar contraseña" />
            <asp:TextBox ID="txtConfirmar" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
            <asp:RequiredFieldValidator ID="rfvConfirmar" runat="server" ControlToValidate="txtConfirmar"
                ErrorMessage="Repite la contraseña." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
            <asp:CompareValidator ID="cvConfirmar" runat="server" ControlToValidate="txtConfirmar" ControlToCompare="txtContrasena"
                ErrorMessage="Las contraseñas no coinciden." Display="Dynamic" CssClass="error-validacion" ValidationGroup="Registro" />
        </div>

        <div class="acciones">
            <asp:Button ID="btnRegistrar" runat="server" Text="Crear mi cuenta" CssClass="boton boton-primario"
                ValidationGroup="Registro" OnClick="btnRegistrar_Click" />
        </div>
        <p>¿Ya tienes cuenta? <a runat="server" href="~/Account/Login.aspx">Inicia sesión</a></p>
    </div>
</asp:Content>
