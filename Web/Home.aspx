<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="Web.Home" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Mis trámites · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <pg:Navegacion runat="server" />

        <main class="pagina">
            <div class="encabezado">
                <h1>¿Qué trámite quiere hacer?</h1>
                <p>Elija una opción. Puede volver a esta pantalla desde «Inicio» en la barra superior.</p>
            </div>

            <div class="tramites">
                <a href="Solicitud.aspx" class="tramite">
                    <strong>Solicitar pasaporte</strong>
                    <span>Para usted, si tiene 18 años o más. Tenga a mano su foto, su cédula y su acta de nacimiento.</span>
                    <em>Empezar solicitud</em>
                </a>
                <a href="SolicitudMenores.aspx" class="tramite">
                    <strong>Solicitar para un menor</strong>
                    <span>Necesitará los datos del tutor legal y una carta de autorización firmada.</span>
                    <em>Empezar solicitud</em>
                </a>
            </div>

            <section class="consultas">
                <h2>Consultas y renovación</h2>
                <ul class="lista-enlaces">
                    <li><a href="VerSolicitudes.aspx"><strong>Mis solicitudes</strong><span>Vea si sus solicitudes están pendientes, aprobadas o denegadas.</span></a></li>
                    <li><a href="MisPasaportes.aspx"><strong>Mis pasaportes</strong><span>Pasaportes emitidos a su nombre, con sus fechas de expedición y vencimiento.</span></a></li>
                    <li><a href="Renovacion.aspx"><strong>Renovar pasaporte</strong><span>Para un pasaporte vencido o que está por vencer.</span></a></li>
                </ul>
            </section>
        </main>

        <footer class="pie">
            <div class="pie-contenido">
                <span>&copy; <%= DateTime.Now.Year %> PassGO, sistema de pasaportes</span>
                <span>Proyecto académico</span>
            </div>
        </footer>
    </form>
</body>
</html>
