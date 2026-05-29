using System;
using System.Collections.Generic;

namespace DL;

public partial class Promedio
{
    public int IdPromedio { get; set; }

    public int? IdCandidato { get; set; }

    public string? PromedioUniversidad { get; set; }

    public string? PromedioPreparatoria { get; set; }

    public string? PromedioSecundaria { get; set; }

    public virtual Candidato? IdCandidatoNavigation { get; set; }
}
