<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="CrearUsuario.aspx.cs" Inherits="Web.CrearUsuario" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Crear cuenta · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <pg:Navegacion runat="server" Publico="true" />

        <main class="acceso">
            <div class="acceso-texto">
                <h1>Cree su cuenta en un minuto</h1>
                <p>La necesita para pedir, renovar y seguir sus pasaportes. Entrará siempre con su número de cédula.</p>
                <ul>
                    <li>Escriba su nombre tal como aparece en la cédula</li>
                    <li>Use una contraseña que no use en otros sitios</li>
                </ul>
            </div>

            <div class="tarjeta-acceso">
                <h2>Crear cuenta</h2>
                <p class="sub">Todos los campos son obligatorios.</p>

                <div class="campos">
                    <div class="campo mitad">
                        <asp:Label ID="lblNombre" runat="server" Text="Nombre" AssociatedControlID="txtNombre"></asp:Label>
                        <asp:TextBox ID="txtNombre" runat="server" placeholder="Ana Lucía" autocomplete="given-name"></asp:TextBox>
                    </div>
                    <div class="campo mitad">
                        <asp:Label ID="lblApellido" runat="server" Text="Apellido" AssociatedControlID="txtApellido"></asp:Label>
                        <asp:TextBox ID="txtApellido" runat="server" placeholder="Pérez" autocomplete="family-name"></asp:TextBox>
                    </div>
                    <div class="campo mitad">
                        <asp:Label ID="lblCedula" runat="server" Text="Cédula" AssociatedControlID="txtCedula"></asp:Label>
                        <asp:TextBox ID="txtCedula" runat="server" placeholder="Sin guiones" autocomplete="username" inputmode="numeric"></asp:TextBox>
                    </div>
                    <div class="campo mitad">
                        <asp:Label ID="lblSexo" runat="server" Text="Sexo" AssociatedControlID="ddlSexo"></asp:Label>
                        <asp:DropDownList ID="ddlSexo" runat="server">
                            <asp:ListItem Text="Masculino" Value="M" />
                            <asp:ListItem Text="Femenino" Value="F" />
                        </asp:DropDownList>
                    </div>
                    <div class="campo">
                        <asp:Label ID="lblClave" runat="server" Text="Contraseña" AssociatedControlID="txtClave"></asp:Label>
                        <asp:TextBox ID="txtClave" runat="server" TextMode="Password" placeholder="Cree una contraseña" autocomplete="new-password"></asp:TextBox>
                        <label class="mostrar-clave"><input type="checkbox" data-mostrar="txtClave" /> Mostrar contraseña</label>
                    </div>
                </div>

                <asp:Label ID="lblMensaje" runat="server" Visible="false" CssClass="aviso aviso-error" />

                <asp:Button ID="btnCrear" runat="server" Text="Crear cuenta" OnClick="btnCrear_Click" CssClass="boton boton-ancho" />

                <p class="alterno">¿Ya tiene cuenta? <a href="Login.aspx">Inicie sesión</a></p>
                <div class="mrz" aria-hidden="true">P&lt;PASSGO&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;</div>
            </div>
        </main>
    </form>
    <script src="Scripts/passgo.js"></script>
</body>
</html>
