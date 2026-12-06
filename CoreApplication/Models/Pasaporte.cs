using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoreApplication.Models;

public partial class Pasaporte
{
    [Display(Name = "Nº pasaporte")]
    public int PasNumero { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio.")]
    [Display(Name = "Nº solicitud")]
    public int? SolNumero { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio.")]
    [Display(Name = "Nº usuario")]
    public int? UsuNum { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio.")]
    [Display(Name = "Código de país")]
    public string? PasCodigoPais { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio.")]
    [Display(Name = "Nacionalidad")]
    public string? PasNacionalidad { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio.")]
    [Display(Name = "Fecha de expedición")]
    public DateOnly? PasFechaExpedicion { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio.")]
    [Display(Name = "Fecha de expiración")]
    public DateOnly? PasFechaExpiracion { get; set; }
    [Display(Name = "Firma")]
    public byte[]? PasFirma { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio.")]
    [Display(Name = "Estado")]
    public string? PasEstado { get; set; }

    [Display(Name = "Solicitud")]
    public virtual Solicitud? SolNumeroNavigation { get; set; }

    [Display(Name = "Usuario")]
    public virtual Usuario? UsuNumNavigation { get; set; }
}
