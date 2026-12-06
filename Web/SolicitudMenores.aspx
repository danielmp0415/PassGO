<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SolicitudMenores.aspx.cs" Inherits="Web.SolicitudMenores" Async="True" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Pasaporte para un menor · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <pg:Navegacion runat="server" />

        <main class="pagina pagina-estrecha">
            <a class="migas" href="Home.aspx">Volver a mis trámites</a>
            <div class="encabezado">
                <h1>Pasaporte para un menor de edad</h1>
                <p>La llena el padre, la madre o el tutor legal. Los campos con * son obligatorios.</p>
            </div>

            <div class="hoja">
                <section class="seccion">
                    <div class="seccion-titulo"><h2>Datos del menor</h2></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="txtNombre" class="requerido">Nombres</label>
                            <asp:TextBox ID="txtNombre" runat="server" required="required" />
                        </div>
                        <div class="campo">
                            <label for="txtApellido" class="requerido">Apellidos</label>
                            <asp:TextBox ID="txtApellido" runat="server" required="required" />
                        </div>
                        <div class="campo">
                            <label for="txtFechaNacimiento" class="requerido">Fecha de nacimiento</label>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date" required="required" />
                        </div>
                        <div class="campo">
                            <label for="ddlSexo" class="requerido">Sexo</label>
                            <asp:DropDownList ID="ddlSexo" runat="server" required="required">
                                <asp:ListItem Text="Seleccione…" Value="" />
                                <asp:ListItem Text="Masculino" Value="M" />
                                <asp:ListItem Text="Femenino" Value="F" />
                            </asp:DropDownList>
                        </div>
                        <div class="campo">
                            <label for="txtLugarNacimiento" class="requerido">Lugar de nacimiento</label>
                            <asp:TextBox ID="txtLugarNacimiento" runat="server" required="required" placeholder="Ciudad o provincia" />
                        </div>
                        <div class="campo">
                            <label for="txtPaisNacimiento" class="requerido">País de nacimiento</label>
                            <asp:TextBox ID="txtPaisNacimiento" runat="server" required="required" list="paises" autocomplete="off" placeholder="Escriba y elija de la lista" />
                        </div>
                        <div class="campo c6">
                            <label for="txtDireccion" class="requerido">Dirección</label>
                            <asp:TextBox ID="txtDireccion" runat="server" required="required" placeholder="Calle, número, sector y ciudad" />
                        </div>
                        <div class="campo">
                            <label for="fuFoto" class="requerido">Foto del menor</label>
                            <asp:FileUpload ID="fuFoto" runat="server" required="required" accept="image/*" />
                        </div>
                        <div class="campo">
                            <label for="fuFotoActa" class="requerido">Acta de nacimiento</label>
                            <asp:FileUpload ID="fuFotoActa" runat="server" required="required" accept="image/*" />
                        </div>
                    </div>
                </section>

                <section class="seccion">
                    <div class="seccion-titulo"><h2>Tutor legal</h2><p>Quien autoriza el viaje del menor.</p></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="txtTutorNombre" class="requerido">Nombres</label>
                            <asp:TextBox ID="txtTutorNombre" runat="server" required="required" />
                        </div>
                        <div class="campo">
                            <label for="txtTutorApellido" class="requerido">Apellidos</label>
                            <asp:TextBox ID="txtTutorApellido" runat="server" required="required" />
                        </div>
                        <div class="campo c2">
                            <label for="txtTutorCedula" class="requerido">Cédula</label>
                            <asp:TextBox ID="txtTutorCedula" runat="server" required="required" inputmode="numeric" placeholder="Sin guiones" />
                        </div>
                        <div class="campo c2">
                            <label for="txtTutorFechaNac" class="requerido">Fecha de nacimiento</label>
                            <asp:TextBox ID="txtTutorFechaNac" runat="server" TextMode="Date" required="required" />
                        </div>
                        <div class="campo c2">
                            <label for="txtTutorPais" class="requerido">País de nacimiento</label>
                            <asp:TextBox ID="txtTutorPais" runat="server" required="required" list="paises" autocomplete="off" placeholder="Escriba y elija de la lista" />
                        </div>
                        <div class="campo c6">
                            <label for="txtTutorDireccion" class="requerido">Dirección</label>
                            <asp:TextBox ID="txtTutorDireccion" runat="server" required="required" />
                        </div>
                        <div class="campo c6">
                            <label for="fuCartaAutorizacion" class="requerido">Carta de autorización firmada</label>
                            <asp:FileUpload ID="fuCartaAutorizacion" runat="server" required="required" accept=".pdf,image/*" />
                            <span class="ayuda">PDF de hasta 10 MB, o una foto de la carta.</span>
                        </div>
                    </div>
                </section>

                <section class="seccion">
                    <div class="seccion-titulo"><h2>Contacto</h2><p>Le avisaremos aquí cuando el pasaporte esté listo.</p></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="txtCorreo" class="requerido">Correo electrónico</label>
                            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" required="required" autocomplete="email" />
                        </div>
                        <div class="campo">
                            <label for="txtTelefono" class="requerido">Teléfono</label>
                            <asp:TextBox ID="txtTelefono" runat="server" TextMode="Phone" required="required" autocomplete="tel" />
                        </div>
                        <div class="campo c6">
                            <label for="txtOficina" class="requerido">Oficina donde hará el trámite</label>
                            <asp:TextBox ID="txtOficina" runat="server" required="required" />
                        </div>
                    </div>
                </section>

                <asp:Label ID="lblMensaje" runat="server" CssClass="aviso aviso-ok" />
                <asp:Label ID="lblError" runat="server" CssClass="aviso aviso-error" />

                <div class="acciones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Enviar solicitud" CssClass="boton" OnClick="btnGuardar_Click" />
                    <span class="nota">El menor debe presentarse en la oficina con su tutor.</span>
                </div>
            </div>
        </main>

        <footer class="pie">
            <div class="pie-contenido">
                <span>&copy; <%= DateTime.Now.Year %> PassGO, sistema de pasaportes</span>
                <span>Proyecto académico</span>
            </div>
        </footer>
        <datalist id="paises"><%= Web.Paises.OpcionesHtml() %></datalist>
    </form>
    <script src="Scripts/passgo.js"></script>
</body>
</html>
