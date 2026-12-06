<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VerSolicitudes.aspx.cs" Inherits="Web.VerSolicitudes" Async="true" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Mis solicitudes · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <pg:Navegacion runat="server" />

        <main class="pagina pagina-estrecha">
            <a class="migas" href="Home.aspx">Volver a mis trámites</a>
            <div class="encabezado">
                <h1>Mis solicitudes</h1>
                <p>Todas las solicitudes hechas con su cuenta y en qué estado están.</p>
            </div>

            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" CssClass="boton" Text="Consultar solicitudes" />

            <div class="tabla-desplazable">
                <asp:Label ID="Label1" runat="server" CssClass="resultado" EnableViewState="false"></asp:Label>
            </div>
        </main>

        <footer class="pie">
            <div class="pie-contenido">
                <span>&copy; <%= DateTime.Now.Year %> PassGO, sistema de pasaportes</span>
                <span>Proyecto académico</span>
            </div>
        </footer>
    </form>
    <script src="Scripts/passgo.js"></script>
</body>
</html>
