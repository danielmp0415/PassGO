using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Integracion.Models;

public partial class Pasaporte
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PasNumero { get; set; }

    public int? SolNumero { get; set; }

    public int? UsuNum { get; set; }

    public string? PasCodigoPais { get; set; }

    public string? PasNacionalidad { get; set; }

    public DateOnly? PasFechaExpedicion { get; set; }

    public DateOnly? PasFechaExpiracion { get; set; }

    public byte[]? PasFirma { get; set; }

    public string? PasEstado { get; set; }

    public virtual Solicitud? SolNumeroNavigation { get; set; }

    public virtual Usuario? UsuNumNavigation { get; set; }
}
