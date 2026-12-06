using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Integracion.Models;

public partial class Solicitud
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int SolNumero { get; set; }

    public string? SolCedula { get; set; }

    public string? SolCorreo { get; set; }

    public string? SolTelefono { get; set; }

    public string? SolOficina { get; set; }

    public string? SolRazon { get; set; }

    public string? SolNombre { get; set; }

    public string? SolApellido { get; set; }

    public string? SolDireccion { get; set; }

    public DateOnly? SolFechaNacimiento { get; set; }

    public string? SolLugarNacimiento { get; set; }

    public string? SolPaisNacimiento { get; set; }

    public string? SolSexo { get; set; }

    public string? SolTipo { get; set; }

    public byte[]? SolFoto { get; set; }

    public byte[]? SolActaNac { get; set; }

    public byte[]? SolFotoCedula { get; set; }

    public string? SolMotivoRenovacion { get; set; }

    public string? SolEstado { get; set; }

    public int? UsuNum { get; set; }

    public int? EmpNum { get; set; }

    public virtual ICollection<DatosTutor> DatosTutors { get; set; } = new List<DatosTutor>();

    public virtual Empleado? EmpNumNavigation { get; set; }

    public virtual ICollection<Pasaporte> Pasaportes { get; set; } = new List<Pasaporte>();

    public virtual Usuario? UsuNumNavigation { get; set; }
}
