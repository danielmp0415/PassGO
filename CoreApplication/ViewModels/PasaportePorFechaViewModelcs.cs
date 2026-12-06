namespace CoreApplication.ViewModels
{
    public class PasaportesPorFechaViewModel
    {
        public DateOnly Fecha { get; set; }
        public int Cantidad { get; set; }
    }
    public class EntregadoPendienteViewModel
    {
        public string Estado { get; set; } = null!;
        public int Cantidad { get; set; }
    }
    public class TendenciaMensualViewModel
    {
        public string Periodo { get; set; } = null!; // "YYYY-MM"
        public int Cantidad { get; set; }
    }
    public class RevenuePorTipoViewModel
    {
        public string Tipo { get; set; } = null!;  // "Normal" o "Express"
        public decimal Total { get; set; }
    }
}