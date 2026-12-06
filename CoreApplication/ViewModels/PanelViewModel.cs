namespace CoreApplication.ViewModels
{
    /// <summary>Cifras del panel de inicio del Core.</summary>
    public class PanelViewModel
    {
        public int SolicitudesTotal { get; set; }
        public int SolicitudesPorRevisar { get; set; }
        public int SolicitudesAprobadas { get; set; }
        public int SolicitudesDenegadas { get; set; }
        public int PasaportesTotal { get; set; }
        public int PasaportesEntregados { get; set; }
        public int Usuarios { get; set; }
        public int Empleados { get; set; }

        public List<Conteo> SolicitudesPorEstado { get; set; } = new();
        public List<Conteo> SolicitudesPorTipo { get; set; } = new();
        public List<Conteo> PasaportesPorEstado { get; set; } = new();
        public List<SolicitudResumen> Recientes { get; set; } = new();
    }

    public class Conteo
    {
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; }
    }

    public class SolicitudResumen
    {
        public int Numero { get; set; }
        public string Solicitante { get; set; } = "";
        public string? Tipo { get; set; }
        public string? Estado { get; set; }
        public string? Oficina { get; set; }
    }
}
