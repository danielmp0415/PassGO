using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Integracion.Models;



public partial class DatosTutor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TutNumero { get; set; }

    public int? SolNumero { get; set; }

    public string? TutNombre { get; set; }

    public string? TutApellido { get; set; }

    public string? TutDireccion { get; set; }

    public DateOnly? TutFechaNacimiento { get; set; }

    public string? TutPaisNacimiento { get; set; }

    public byte[]? TutCartaAutorizacion { get; set; }

    public virtual Solicitud? SolNumeroNavigation { get; set; }
}
