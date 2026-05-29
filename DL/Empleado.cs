using System;
using System.Collections.Generic;

namespace DL;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string? Rfc { get; set; }

    public string? NumeroEmpleado { get; set; }

    public string? Nombre { get; set; }

    public DateOnly? FechaControl { get; set; }

    public decimal? Salario { get; set; }
}
