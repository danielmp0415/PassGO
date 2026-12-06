using System;
using System.Collections.Generic;

namespace Core.Models;

public partial class Empleado
{
    public int EmpNum { get; set; }

    public string? EmpNombre { get; set; }

    public string? EmpApellido { get; set; }

    public string? EmpUsuario { get; set; }

    public string? EmpClave { get; set; }

    public string? EmpCedula { get; set; }

    public DateOnly? EmpFechaIngreso { get; set; }

    public string? EmpSexo { get; set; }

    public string? EmpRol { get; set; }

    public virtual ICollection<Solicitud> Solicituds { get; set; } = new List<Solicitud>();
}
