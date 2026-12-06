using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoreApplication.Models;

public partial class DatosTutor
{
    [Display(Name = "Nº tutor")]
    public int TutNumero { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Nº solicitud")]
    public int? SolNumero { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Nombre")]
    public string? TutNombre { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Apellido")]
    public string? TutApellido { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Dirección")]
    public string? TutDireccion { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Fecha de nacimiento")]
    public DateOnly? TutFechaNacimiento { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "País de nacimiento")]
    public string? TutPaisNacimiento { get; set; }
    [Display(Name = "Carta de autorización")]
    public byte[]? TutCartaAutorizacion { get; set; }
    [Display(Name = "Solicitud")]
    public virtual Solicitud? SolNumeroNavigation { get; set; }
}
