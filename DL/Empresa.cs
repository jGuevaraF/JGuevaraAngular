using System;
using System.Collections.Generic;

namespace DL;

public partial class Empresa
{
    public int IdEmpresa { get; set; }

    public string NombreEmpresa { get; set; } = null!;

    public virtual ICollection<EmpresaDireccion> EmpresaDireccions { get; set; } = new List<EmpresaDireccion>();
}
