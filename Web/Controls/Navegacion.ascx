<%@ Control Language="C#" ClassName="Navegacion" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="System.Linq" %>
<%--
    Barra superior común a todas las páginas del portal.
    Publico="true": visitante sin sesión (Inicio, Login, Crear usuario).
    Si no, muestra los trámites del ciudadano y "Salir".
--%>
<script runat="server">
    public bool Publico { get; set; }

    private string PaginaActual
    {
        get { return Path.GetFileNameWithoutExtension(Request.Path); }
    }

    /// <summary>Marca el enlace de la página abierta. Admite varias páginas separadas por "|".</summary>
    protected string Activo(string paginas)
    {
        bool activa = paginas.Split('|').Any(p => string.Equals(p, PaginaActual, StringComparison.OrdinalIgnoreCase));
        return activa ? " class=\"activo\" aria-current=\"page\"" : "";
    }

    protected string ActivoGrupo(string paginas)
    {
        bool activa = paginas.Split('|').Any(p => string.Equals(p, PaginaActual, StringComparison.OrdinalIgnoreCase));
        return activa ? " class=\"activo\"" : "";
    }
</script>

<header class="barra">
    <div class="barra-contenido">
        <a class="marca" href="<%= Publico ? "Inicio.aspx" : "Home.aspx" %>">
            <span class="marca-icono" aria-hidden="true"></span>
            PassGO <small>Portal de pasaportes</small>
        </a>
        <nav aria-label="Menú principal">
            <ul class="menu">
            <% if (Publico) { %>
                <li><a href="Inicio.aspx"<%= Activo("Inicio|Default") %>>Inicio</a></li>
                <li><a href="Login.aspx"<%= Activo("Login") %>>Iniciar sesión</a></li>
                <li><a href="CrearUsuario.aspx"<%= Activo("CrearUsuario") %>>Crear cuenta</a></li>
            <% } else { %>
                <li><a href="Home.aspx"<%= Activo("Home") %>>Inicio</a></li>
                <li>
                    <details<%= ActivoGrupo("Solicitud|SolicitudMenores") %>>
                        <summary>Solicitar pasaporte</summary>
                        <ul class="submenu">
                            <li><a href="Solicitud.aspx">Mayor de edad<span>Primera vez, 18 años o más</span></a></li>
                            <li><a href="SolicitudMenores.aspx">Menor de edad<span>Con datos y autorización del tutor</span></a></li>
                        </ul>
                    </details>
                </li>
                <li><a href="Renovacion.aspx"<%= Activo("Renovacion") %>>Renovar</a></li>
                <li><a href="VerSolicitudes.aspx"<%= Activo("VerSolicitudes") %>>Mis solicitudes</a></li>
                <li><a href="MisPasaportes.aspx"<%= Activo("MisPasaportes") %>>Mis pasaportes</a></li>
                <li><a class="salir" href="Login.aspx?salir=1">Salir</a></li>
            <% } %>
            </ul>
        </nav>
    </div>
</header>
<script>
    // Cierra el submenú al hacer clic fuera o al pulsar Escape.
    (function () {
        document.addEventListener('click', function (e) {
            document.querySelectorAll('.menu details[open]').forEach(function (d) {
                if (!d.contains(e.target)) d.removeAttribute('open');
            });
        });
        document.addEventListener('keydown', function (e) {
            if (e.key !== 'Escape') return;
            document.querySelectorAll('.menu details[open]').forEach(function (d) {
                d.removeAttribute('open');
                d.querySelector('summary').focus();
            });
        });
    })();
</script>
