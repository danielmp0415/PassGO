using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoreApplication.Models;

public partial class Solicitud
{
    [Display(Name = "Nº solicitud")]
    public int SolNumero { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Cédula")]
    public string? SolCedula { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Correo")]
    public string? SolCorreo { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Teléfono")]
    public string? SolTelefono { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Oficina")]
    public string? SolOficina { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Razón")]
    public string? SolRazon { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Nombre")]
    public string? SolNombre { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Apellido")]
    public string? SolApellido { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Dirección")]
    public string? SolDireccion { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Fecha de nacimiento")]
    public DateOnly? SolFechaNacimiento { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Lugar de nacimiento")]
    public string? SolLugarNacimiento { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "País de nacimiento")]
    public string? SolPaisNacimiento { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Sexo")]
    public string? SolSexo { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Tipo")]
    public string? SolTipo { get; set; }
    [Display(Name = "Foto")]
    public byte[]? SolFoto { get; set; }
    [Display(Name = "Acta de nacimiento")]
    public byte[]? SolActaNac { get; set; }
    [Display(Name = "Foto de cédula")]
    public byte[]? SolFotoCedula { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Motivo de renovación")]
    public string? SolMotivoRenovacion { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Estado")]
    public string? SolEstado { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Nº usuario")]
    public int? UsuNum { get; set; }
    [Required(ErrorMessage = "Este campo es obligatorio.")]
    [Display(Name = "Nº empleado")]
    public int? EmpNum { get; set; }

    public virtual ICollection<DatosTutor>? DatosTutors { get; set; } = new List<DatosTutor>();

    [Display(Name = "Empleado")]
    public virtual Empleado? EmpNumNavigation { get; set; }

    public virtual ICollection<Pasaporte>? Pasaportes { get; set; } = new List<Pasaporte>();

    [Display(Name = "Usuario")]
    public virtual Usuario? UsuNumNavigation { get; set; }
}
