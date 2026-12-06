using Integracion.Models;

namespace Integracion.DTOs.Update
{
    public class DatosTutorUpdateDto
    {
        public int TutNumero { get; set; }

        public int? SolNumero { get; set; }

        public string? TutNombre { get; set; }

        public string? TutApellido { get; set; }

        public string? TutDireccion { get; set; }

        public DateOnly? TutFechaNacimiento { get; set; }

        public string? TutPaisNacimiento { get; set; }

        public byte[]? TutCartaAutorizacion { get; set; }
    }
}