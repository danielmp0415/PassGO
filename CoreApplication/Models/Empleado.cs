using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoreApplication.Models;

public partial class Empleado
{
    [Display(Name = "Nº empleado")]
    public int EmpNum { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Nombre")]
    public string? EmpNombre { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Apellido")]
    public string? EmpApellido { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Usuario")]
    public string? EmpUsuario { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Clave")]
    public string? EmpClave { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Cédula")]
    public string? EmpCedula { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Fecha de ingreso")]
    public DateOnly? EmpFechaIngreso { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Sexo")]
    public string? EmpSexo { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Rol")]
    public string? EmpRol { get; set; }

    public virtual ICollection<Solicitud> Solicituds { get; set; } = new List<Solicitud>();
}
