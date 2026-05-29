using System;
using System.Collections.Generic;

namespace DL;

public partial class EmpresaDireccion
{
    public int IdEmpresaDireccion { get; set; }

    public int? IdEmpresa { get; set; }

    public string? Latitud { get; set; }

    public string? Longitud { get; set; }

    public virtual Empresa? IdEmpresaNavigation { get; set; }
}
