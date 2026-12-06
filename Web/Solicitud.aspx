<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Solicitud.aspx.cs" Inherits="Web.Solicitud" Async="True" %>
<%@ Register Src="~/Controls/Navegacion.ascx" TagPrefix="pg" TagName="Navegacion" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Solicitar pasaporte · PassGO</title>
    <link href="~/Content/passgo.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <pg:Navegacion runat="server" />

        <main class="pagina pagina-estrecha">
            <a class="migas" href="Home.aspx">Volver a mis trámites</a>
            <div class="encabezado">
                <h1>Solicitud de pasaporte</h1>
                <p>Para personas de 18 años o más. Escriba los datos tal como aparecen en su cédula. Los campos con * son obligatorios.</p>
            </div>

            <div class="hoja">
                <section class="seccion">
                    <div class="seccion-titulo"><h2>Datos personales</h2></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="txtNombre" class="requerido">Nombres</label>
                            <asp:TextBox ID="txtNombre" runat="server" autocomplete="given-name" />
                        </div>
                        <div class="campo">
                            <label for="txtApellido" class="requerido">Apellidos</label>
                            <asp:TextBox ID="txtApellido" runat="server" autocomplete="family-name" />
                        </div>
                        <div class="campo">
                            <label for="txtCedula" class="requerido">Cédula</label>
                            <asp:TextBox ID="txtCedula" runat="server" inputmode="numeric" placeholder="Sin guiones" />
                        </div>
                        <div class="campo">
                            <label for="ddlSexo" class="requerido">Sexo</label>
                            <asp:DropDownList ID="ddlSexo" runat="server">
                                <asp:ListItem Text="Masculino" Value="M" />
                                <asp:ListItem Text="Femenino" Value="F" />
                            </asp:DropDownList>
                        </div>
                        <div class="campo c2">
                            <label for="txtFechaNacimiento" class="requerido">Fecha de nacimiento</label>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date" />
                        </div>
                        <div class="campo c2">
                            <label for="txtLugarNacimiento" class="requerido">Lugar de nacimiento</label>
                            <asp:TextBox ID="txtLugarNacimiento" runat="server" placeholder="Ciudad o provincia" />
                        </div>
                        <div class="campo c2">
                            <label for="txtPaisNacimiento" class="requerido">País de nacimiento</label>
                            <asp:TextBox ID="txtPaisNacimiento" runat="server" list="paises" autocomplete="off" placeholder="Escriba y elija de la lista" />
                        </div>
                        <div class="campo c6">
                            <label for="txtDireccion" class="requerido">Dirección</label>
                            <asp:TextBox ID="txtDireccion" runat="server" autocomplete="street-address" placeholder="Calle, número, sector y ciudad" />
                        </div>
                    </div>
                </section>

                <section class="seccion">
                    <div class="seccion-titulo"><h2>Contacto</h2><p>Le avisaremos aquí cuando su pasaporte esté listo.</p></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="txtCorreo" class="requerido">Correo electrónico</label>
                            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" autocomplete="email" />
                        </div>
                        <div class="campo">
                            <label for="txtTelefono" class="requerido">Teléfono</label>
                            <asp:TextBox ID="txtTelefono" runat="server" TextMode="Phone" autocomplete="tel" />
                        </div>
                    </div>
                </section>

                <section class="seccion">
                    <div class="seccion-titulo"><h2>Trámite</h2></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="ddlTipo" class="requerido">Tipo de pasaporte</label>
                            <asp:DropDownList ID="ddlTipo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipo_SelectedIndexChanged">
                                <asp:ListItem Text="Ordinario" Value="Ordinario" />
                                <asp:ListItem Text="Oficial" Value="Oficial" />
                                <asp:ListItem Text="Diplomático" Value="Diplomático" />
                            </asp:DropDownList>
                        </div>
                        <div class="campo">
                            <label for="txtOficina" class="requerido">Oficina donde lo retirará</label>
                            <asp:TextBox ID="txtOficina" runat="server" />
                        </div>
                        <div class="campo c6">
                            <label for="txtRazon" class="requerido">Motivo del viaje</label>
                            <asp:TextBox ID="txtRazon" runat="server" placeholder="Turismo, estudios, trabajo…" />
                        </div>
                    </div>
                </section>

                <section class="seccion">
                    <div class="seccion-titulo"><h2>Documentos</h2><p>Fotos claras y legibles. Sirven las del celular.</p></div>
                    <div class="campos">
                        <div class="campo c2">
                            <label for="fuFoto" class="requerido">Foto de rostro</label>
                            <asp:FileUpload ID="fuFoto" runat="server" accept="image/*" />
                        </div>
                        <div class="campo c2">
                            <label for="fuFotoCedula" class="requerido">Foto de la cédula</label>
                            <asp:FileUpload ID="fuFotoCedula" runat="server" accept="image/*" />
                        </div>
                        <div class="campo c2">
                            <label for="fuFotoActa" class="requerido">Acta de nacimiento</label>
                            <asp:FileUpload ID="fuFotoActa" runat="server" accept="image/*" />
                        </div>
                    </div>
                    <p class="archivos-nota">Imágenes JPG o PNG. Las fotos grandes se reducen automáticamente al enviarlas.</p>
                </section>

                <asp:Panel ID="pnlTutor" runat="server" CssClass="seccion" Visible="False">
                    <div class="seccion-titulo"><h2>Datos del tutor</h2></div>
                    <div class="campos">
                        <div class="campo">
                            <label for="txtTutorNombre">Nombres</label>
                            <asp:TextBox ID="txtTutorNombre" runat="server" />
                        </div>
                        <div class="campo">
                            <label for="txtTutorApellido">Apellidos</label>
                            <asp:TextBox ID="txtTutorApellido" runat="server" />
                        </div>
                        <div class="campo c6">
                            <label for="txtTutorDireccion">Dirección</label>
                            <asp:TextBox ID="txtTutorDireccion" runat="server" />
                        </div>
                        <div class="campo">
                            <label for="txtTutorFechaNac">Fecha de nacimiento</label>
                            <asp:TextBox ID="txtTutorFechaNac" runat="server" TextMode="Date" />
                        </div>
                        <div class="campo">
                            <label for="txtTutorPais">País</label>
                            <asp:TextBox ID="txtTutorPais" runat="server" list="paises" autocomplete="off" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Label ID="Label22" runat="server" CssClass="aviso" />

                <div class="acciones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Enviar solicitud" CssClass="boton" OnClick="btnGuardar_Click" />
                    <span class="nota">Después del envío, pase por la oficina para el pago.</span>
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
