using System;
using System.Collections.Generic;

namespace DL;

public partial class BolsaTrabajo
{
    public int IdBolsaTrabajo { get; set; }

    public string? NombreBolsaTrabajo { get; set; }

    public virtual ICollection<Candidato> Candidatos { get; set; } = new List<Candidato>();
}
