<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Web.Login" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar sesión · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <pg:Navegacion runat="server" Publico="true" />

        <main class="acceso">
            <div class="acceso-texto">
                <h1>Bienvenido de nuevo</h1>
                <p>Entre con su cédula para continuar sus trámites.</p>
                <ul>
                    <li>Solicite un pasaporte para usted o para un menor</li>
                    <li>Renueve un pasaporte que vence pronto</li>
                    <li>Consulte el estado de sus solicitudes</li>
                </ul>
            </div>

            <div class="tarjeta-acceso">
                <h2>Iniciar sesión</h2>
                <p class="sub">Use la cédula y la contraseña de su cuenta.</p>

                <div class="campos">
                    <div class="campo">
                        <asp:Label ID="lblUsuario" runat="server" Text="Cédula" AssociatedControlID="txtUsuario"></asp:Label>
                        <asp:TextBox ID="txtUsuario" runat="server" placeholder="Ej. 40212345678" autocomplete="username" inputmode="numeric"></asp:TextBox>
                    </div>
                    <div class="campo">
                        <asp:Label ID="lblClave" runat="server" Text="Contraseña" AssociatedControlID="txtClave"></asp:Label>
                        <asp:TextBox ID="txtClave" runat="server" TextMode="Password" placeholder="Su contraseña" autocomplete="current-password"></asp:TextBox>
                        <label class="mostrar-clave"><input type="checkbox" data-mostrar="txtClave" /> Mostrar contraseña</label>
                    </div>
                </div>

                <asp:Label ID="lblResultado" runat="server" CssClass="aviso aviso-error"></asp:Label>

                <asp:Button ID="btnLogin" runat="server" Text="Iniciar sesión" OnClick="btnLogin_Click" CssClass="boton boton-ancho" />

                <p class="alterno">¿No tiene cuenta? <a href="CrearUsuario.aspx">Cree una aquí</a></p>
                <div class="mrz" aria-hidden="true">P&lt;PASSGO&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;</div>
            </div>
        </main>
    </form>
    <script src="Scripts/passgo.js"></script>
</body>
</html>
