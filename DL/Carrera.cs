using System;
using System.Collections.Generic;

namespace DL;

public partial class Carrera
{
    public int IdCarrera { get; set; }

    public string? NombreCarrera { get; set; }

    public virtual ICollection<Candidato> Candidatos { get; set; } = new List<Candidato>();
}
