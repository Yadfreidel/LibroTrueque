<%@ Page Title="Generar hash (desarrollo) · LibroTrueque" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GenerarHash.aspx.cs" Inherits="LibroTrueque.Tools.GenerarHash" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%-- HERRAMIENTA SOLO PARA DESARROLLO: genera el hash de una contraseña para insertar
         usuarios de prueba directamente en SQL. Solo funciona desde la misma PC (localhost). --%>
    <div class="tarjeta formulario">
        <h1>Generar hash de contraseña</h1>
        <p class="alerta alerta-aviso">Herramienta de desarrollo. Solo funciona desde localhost.</p>
        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtClave" Text="Contraseña" />
            <asp:TextBox ID="txtClave" runat="server" MaxLength="100" />
            <asp:RequiredFieldValidator ID="rfvClave" runat="server" ControlToValidate="txtClave"
                ErrorMessage="Escribe una contraseña." Display="Dynamic" CssClass="error-validacion" />
        </div>
        <asp:Button ID="btnGenerar" runat="server" Text="Generar" CssClass="boton boton-primario" OnClick="btnGenerar_Click" />
        <div class="campo" style="margin-top:16px">
            <asp:Label runat="server" AssociatedControlID="txtHash" Text="Valor para la columna Contrasena" />
            <asp:TextBox ID="txtHash" runat="server" ReadOnly="true" />
        </div>
    </div>
</asp:Content>
