using System;
using System.Collections.Generic;

namespace DL;

public partial class Universidad
{
    public int IdUniversidad { get; set; }

    public string? NombreUniversidad { get; set; }

    public virtual ICollection<Candidato> Candidatos { get; set; } = new List<Candidato>();
}
