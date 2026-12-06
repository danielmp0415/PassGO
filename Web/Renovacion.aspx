<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Renovacion.aspx.cs" Inherits="Web.Renovacion" Async="True" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Renovar pasaporte · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <pg:Navegacion runat="server" />

        <main class="pagina pagina-estrecha">
            <a class="migas" href="Home.aspx">Volver a mis trámites</a>
            <div class="encabezado">
                <h1>Renovar pasaporte</h1>
                <p>Elija el pasaporte que quiere renovar, revise los datos del nuevo y adjunte su firma. Los campos con * son obligatorios.</p>
            </div>

            <div class="hoja">
                <section class="seccion">
                    <div class="seccion-titulo"><h2>Pasaporte a renovar</h2></div>
                    <div class="campos">
                        <div class="campo c6">
                            <label for="ddlPasaporte" class="requerido">Pasaporte actual</label>
                            <asp:DropDownList ID="ddlPasaporte" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlPasaporte_SelectedIndexChanged" />
                            <span class="ayuda">La renovación queda vinculada a la solicitud de este pasaporte.</span>
                        </div>
                    </div>
                </section>

                <section class="seccion">
                    <div class="seccion-titulo"><h2>Datos del nuevo pasaporte</h2><p>Se copian del pasaporte anterior; corríjalos si cambiaron.</p></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="txtNacionalidad" class="requerido">Nacionalidad</label>
                            <asp:TextBox ID="txtNacionalidad" runat="server" required="required" />
                        </div>
                        <div class="campo">
                            <label for="txtPais" class="requerido">País emisor</label>
                            <asp:TextBox ID="txtPais" runat="server" required="required" />
                        </div>
                        <div class="campo">
                            <label for="txtFechaExpedicion" class="requerido">Fecha de expedición</label>
                            <asp:TextBox ID="txtFechaExpedicion" runat="server" TextMode="Date" required="required" />
                        </div>
                        <div class="campo">
                            <label for="txtFechaExpiracion" class="requerido">Fecha de vencimiento</label>
                            <asp:TextBox ID="txtFechaExpiracion" runat="server" TextMode="Date" required="required" />
                        </div>
                    </div>
                </section>

                <section class="seccion">
                    <div class="seccion-titulo"><h2>Firma</h2></div>
                    <div class="campos">
                        <div class="campo c6">
                            <label for="fuFirma" class="requerido">Foto de su firma</label>
                            <asp:FileUpload ID="fuFirma" runat="server" required="required" accept="image/*" />
                            <span class="ayuda">Firme en una hoja blanca con tinta oscura y tómele una foto.</span>
                        </div>
                    </div>
                </section>

                <asp:Label ID="lblResultado" runat="server" CssClass="aviso aviso-ok" />
                <asp:Label ID="lblError" runat="server" CssClass="aviso aviso-error" />

                <div class="acciones">
                    <asp:Button ID="btnRenovar" runat="server" Text="Enviar renovación" CssClass="boton" OnClick="btnRenovar_Click" />
                </div>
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
