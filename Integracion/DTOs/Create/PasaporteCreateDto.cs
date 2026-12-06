namespace Integracion.DTOs.Create
{
    public class PasaporteCreateDto
    {
        public int? SolNumero { get; set; }

        public int? UsuNum { get; set; }

        public string? PasCodigoPais { get; set; }

        public string? PasNacionalidad { get; set; }

        public DateOnly? PasFechaExpedicion { get; set; }

        public DateOnly? PasFechaExpiracion { get; set; }

        public byte[]? PasFirma { get; set; }

        public string? PasEstado { get; set; }
    }
}
