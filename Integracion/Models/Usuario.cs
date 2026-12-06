using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Integracion.Models;

public partial class Usuario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UsuNum { get; set; }

    public string? UsuNombre { get; set; }

    public string? UsuApellido { get; set; }

    public string? UsuCedula { get; set; }

    public string? UsuClave { get; set; }

    public string? UsuSexo { get; set; }

    public virtual ICollection<Pasaporte> Pasaportes { get; set; } = new List<Pasaporte>();

    public virtual ICollection<Solicitud> Solicituds { get; set; } = new List<Solicitud>();
}
