<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="Web.Home" Async="true" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>PassGO, su pasaporte en línea</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <pg:Navegacion runat="server" Publico="true" />

        <section class="portada">
            <div class="portada-contenido">
                <div>
                    <h1>Su pasaporte, sin hacer fila para pedirlo</h1>
                    <p>Llene la solicitud desde casa, adjunte sus documentos y pase por la oficina solo cuando le toque pagar y retirar.</p>
                    <div class="botones">
                        <a class="boton" href="Login.aspx">Iniciar sesión</a>
                        <a class="boton boton-secundario" href="CrearUsuario.aspx">Crear una cuenta</a>
                    </div>
                </div>

                <div class="pagina-datos" aria-hidden="true">
                    <div class="pd-cabecera">
                        <span>PASAPORTE</span>
                        <span>TIPO P</span>
                    </div>
                    <div class="pd-cuerpo">
                        <div class="pd-foto"></div>
                        <dl class="pd-datos">
                            <div class="ancho"><dt>Apellidos</dt><dd>PÉREZ MARTÍNEZ</dd></div>
                            <div class="ancho"><dt>Nombres</dt><dd>ANA LUCÍA</dd></div>
                            <div><dt>Nacionalidad</dt><dd>DOMINICANA</dd></div>
                            <div><dt>Sexo</dt><dd>F</dd></div>
                            <div><dt>Fecha de nacimiento</dt><dd>14 MAR 1996</dd></div>
                            <div><dt>Vence</dt><dd>14 MAR 2036</dd></div>
                        </dl>
                    </div>
                    <div class="mrz">P&lt;DOMPEREZ&lt;MARTINEZ&lt;&lt;ANA&lt;LUCIA&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;<br />PG04821736DOM9603142F3603145&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;&lt;06</div>
                </div>
            </div>
        </section>

        <section class="servicios">
            <div>
                <h2>Cómo funciona</h2>
                <p>El trámite completo tiene cuatro pasos. Puede seguir el estado de su solicitud en cualquier momento.</p>
            </div>
            <ol class="pasos">
                <li><strong>Cree su cuenta</strong><span>Con su número de cédula y una contraseña.</span></li>
                <li><strong>Llene la solicitud</strong><span>Para usted o para un menor a su cargo. Adjunte foto, cédula y acta de nacimiento.</span></li>
                <li><strong>Pague en la oficina</strong><span>El cajero revisa sus documentos y emite la factura del servicio normal o express.</span></li>
                <li><strong>Retire su pasaporte</strong><span>Cuando esté listo aparecerá en «Mis pasaportes». También puede renovarlo desde aquí.</span></li>
            </ol>
        </section>

        <footer class="pie">
            <div class="pie-contenido">
                <span>&copy; <%= DateTime.Now.Year %> PassGO, sistema de pasaportes</span>
                <span>Proyecto académico</span>
            </div>
        </footer>
    </form>
</body>
</html>
