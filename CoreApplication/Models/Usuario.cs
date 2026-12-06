using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoreApplication.Models;

public partial class Usuario
{
    [Display(Name = "Nº usuario")]
    public int UsuNum { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Nombre")]
    public string? UsuNombre { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Apellido")]
    public string? UsuApellido { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Cédula")]
    public string? UsuCedula { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Clave")]
    public string? UsuClave { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Sexo")]
    public string? UsuSexo { get; set; }

    public virtual ICollection<Pasaporte> Pasaportes { get; set; } = new List<Pasaporte>();

    public virtual ICollection<Solicitud> Solicituds { get; set; } = new List<Solicitud>();
}
