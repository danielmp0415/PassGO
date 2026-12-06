<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MisPasaportes.aspx.cs" Inherits="Web.MisPasaportes" Async="true" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Mis pasaportes · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <pg:Navegacion runat="server" />

        <main class="pagina pagina-estrecha">
            <a class="migas" href="Home.aspx">Volver a mis trámites</a>
            <div class="encabezado">
                <h1>Mis pasaportes</h1>
                <p>Pasaportes emitidos a su nombre y su fecha de vencimiento.</p>
            </div>

            <asp:Button ID="btnConsultar" runat="server" OnClick="btnConsultar_Click" CssClass="boton" Text="Consultar pasaportes" />

            <div class="tabla-desplazable">
                <asp:Label ID="lblResultado" runat="server" CssClass="resultado" EnableViewState="false"></asp:Label>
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
