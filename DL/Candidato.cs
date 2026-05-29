using System;
using System.Collections.Generic;

namespace DL;

public partial class Candidato
{
    public int IdCandidato { get; set; }

    public string? Nombre { get; set; }

    public string? ApellidoPaterno { get; set; }

    public string? ApellidoMaterno { get; set; }

    public string? Edad { get; set; }

    public string? Correo { get; set; }

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }

    public byte[]? Foto { get; set; }

    public byte[]? Curriculum { get; set; }

    public int? IdUniversidad { get; set; }

    public int? IdCarrera { get; set; }

    public int? IdBolsaTrabajo { get; set; }

    public int? IdVacante { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual BolsaTrabajo? IdBolsaTrabajoNavigation { get; set; }

    public virtual Carrera? IdCarreraNavigation { get; set; }

    public virtual Universidad? IdUniversidadNavigation { get; set; }

    public virtual Vacante? IdVacanteNavigation { get; set; }

    public virtual ICollection<Promedio> Promedios { get; set; } = new List<Promedio>();
}
