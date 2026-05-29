using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DL;

public partial class DsanchezProgramacionNcapasContext : DbContext
{
    public DsanchezProgramacionNcapasContext()
    {
    }

    public DsanchezProgramacionNcapasContext(DbContextOptions<DsanchezProgramacionNcapasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BolsaTrabajo> BolsaTrabajos { get; set; }

    public virtual DbSet<BusquedaAbiertaView> BusquedaAbiertaViews { get; set; }

    public virtual DbSet<Candidato> Candidatos { get; set; }

    public virtual DbSet<Carrera> Carreras { get; set; }

    public virtual DbSet<Citum> Cita { get; set; }

    public virtual DbSet<Colonium> Colonia { get; set; }

    public virtual DbSet<Direccion> Direccions { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<EmpresaDireccion> EmpresaDireccions { get; set; }

    public virtual DbSet<Estado> Estados { get; set; }

    public virtual DbSet<EstatusCitum> EstatusCita { get; set; }

    public virtual DbSet<EstatusVacante> EstatusVacantes { get; set; }

    public virtual DbSet<Municipio> Municipios { get; set; }

    public virtual DbSet<Piso> Pisos { get; set; }

    public virtual DbSet<Promedio> Promedios { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Universidad> Universidads { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuarioGetAllView> UsuarioGetAllViews { get; set; }

    public virtual DbSet<Vacante> Vacantes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BolsaTrabajo>(entity =>
        {
            entity.HasKey(e => e.IdBolsaTrabajo).HasName("PK__BolsaTra__DABCF0E64CA64039");

            entity.ToTable("BolsaTrabajo");

            entity.Property(e => e.NombreBolsaTrabajo)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BusquedaAbiertaView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BusquedaAbiertaView");

            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Calle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Curp)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.FechaNacimiento)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumeroInterior)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Candidato>(entity =>
        {
            entity.HasKey(e => e.IdCandidato).HasName("PK__Candidat__D5598905EDD065B1");

            entity.ToTable("Candidato");

            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(128)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Edad)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdBolsaTrabajoNavigation).WithMany(p => p.Candidatos)
                .HasForeignKey(d => d.IdBolsaTrabajo)
                .HasConstraintName("FK_IdBolsaTrabajo");

            entity.HasOne(d => d.IdCarreraNavigation).WithMany(p => p.Candidatos)
                .HasForeignKey(d => d.IdCarrera)
                .HasConstraintName("FK_IdCarrera");

            entity.HasOne(d => d.IdUniversidadNavigation).WithMany(p => p.Candidatos)
                .HasForeignKey(d => d.IdUniversidad)
                .HasConstraintName("FK_IdUniversidad");

            entity.HasOne(d => d.IdVacanteNavigation).WithMany(p => p.Candidatos)
                .HasForeignKey(d => d.IdVacante)
                .HasConstraintName("FK_IdVacante");
        });

        modelBuilder.Entity<Carrera>(entity =>
        {
            entity.HasKey(e => e.IdCarrera).HasName("PK__Carrera__884A8F1FB6A0B089");

            entity.ToTable("Carrera");

            entity.Property(e => e.NombreCarrera)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Citum>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PK__Cita__394B0202C597BE3D");

            entity.Property(e => e.FechaHora).HasColumnType("datetime");
            entity.Property(e => e.Url)
                .IsUnicode(false)
                .HasColumnName("URL");

            entity.HasOne(d => d.IdCandidatoNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdCandidato)
                .HasConstraintName("FK_IdCandidato");

            entity.HasOne(d => d.IdEstatusCitaNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdEstatusCita)
                .HasConstraintName("FK_IdEstatusCita");

            entity.HasOne(d => d.IdPisoNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdPiso)
                .HasConstraintName("FK_IdPiso");
        });

        modelBuilder.Entity<Colonium>(entity =>
        {
            entity.HasKey(e => e.IdColonia).HasName("PK__Colonia__A1580F66F44480DD");

            entity.Property(e => e.IdColonia).ValueGeneratedNever();
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdMunicipioNavigation).WithMany(p => p.Colonia)
                .HasForeignKey(d => d.IdMunicipio)
                .HasConstraintName("FK_IdMunicipio");
        });

        modelBuilder.Entity<Direccion>(entity =>
        {
            entity.HasKey(e => e.IdDireccion).HasName("PK__Direccio__1F8E0C763A8EBEB8");

            entity.ToTable("Direccion");

            entity.Property(e => e.Calle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumeroInterior)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdColoniaNavigation).WithMany(p => p.Direccions)
                .HasForeignKey(d => d.IdColonia)
                .HasConstraintName("FK_IdColonia");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Direccions)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_IdUsuario");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PK__Empleado__CE6D8B9E97CCB56C");

            entity.ToTable("Empleado");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NumeroEmpleado)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("RFC");
            entity.Property(e => e.Salario).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa).HasName("PK__Empresa__5EF4033EB1DA729D");

            entity.ToTable("Empresa");

            entity.Property(e => e.NombreEmpresa)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EmpresaDireccion>(entity =>
        {
            entity.HasKey(e => e.IdEmpresaDireccion).HasName("PK__EmpresaD__E771FC1EC00C2F16");

            entity.ToTable("EmpresaDireccion");

            entity.Property(e => e.Latitud)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Longitud)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdEmpresaNavigation).WithMany(p => p.EmpresaDireccions)
                .HasForeignKey(d => d.IdEmpresa)
                .HasConstraintName("FK__EmpresaDi__IdEmp__5AEE82B9");
        });

        modelBuilder.Entity<Estado>(entity =>
        {
            entity.HasKey(e => e.IdEstado).HasName("PK__Estado__FBB0EDC1B09DF7C0");

            entity.ToTable("Estado");

            entity.Property(e => e.IdEstado).ValueGeneratedNever();
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EstatusCitum>(entity =>
        {
            entity.HasKey(e => e.IdEstatusCita).HasName("PK__EstatusC__D2463B08447FE3DF");

            entity.Property(e => e.IdEstatusCita).ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EstatusVacante>(entity =>
        {
            entity.HasKey(e => e.IdEstatusVacante).HasName("PK__EstatusV__977022FA23971244");

            entity.ToTable("EstatusVacante");

            entity.Property(e => e.IdEstatusVacante).ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.HasKey(e => e.IdMunicipio).HasName("PK__Municipi__61005978DF547E80");

            entity.ToTable("Municipio");

            entity.Property(e => e.IdMunicipio).ValueGeneratedNever();
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.Municipios)
                .HasForeignKey(d => d.IdEstado)
                .HasConstraintName("FK_IdEstado");
        });

        modelBuilder.Entity<Piso>(entity =>
        {
            entity.HasKey(e => e.IdPiso).HasName("PK__Piso__F2823D8AB3D65E0D");

            entity.ToTable("Piso");

            entity.Property(e => e.IdPiso).ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Promedio>(entity =>
        {
            entity.HasKey(e => e.IdPromedio).HasName("PK__Promedio__9F560172A816B912");

            entity.ToTable("Promedio");

            entity.Property(e => e.PromedioPreparatoria)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PromedioSecundaria)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PromedioUniversidad)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.IdCandidatoNavigation).WithMany(p => p.Promedios)
                .HasForeignKey(d => d.IdCandidato)
                .HasConstraintName("FK_IdCandidat");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__2A49584C8B09DA1E");

            entity.ToTable("Rol");

            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Universidad>(entity =>
        {
            entity.HasKey(e => e.IdUniversidad).HasName("PK__Universi__3AB492512969A80E");

            entity.ToTable("Universidad");

            entity.Property(e => e.NombreUniversidad)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC077484FEE0");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Email, "UniqueEmail").IsUnique();

            entity.HasIndex(e => e.UserName, "UniqueUserName").IsUnique();

            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Curp)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK_IdRol");
        });

        modelBuilder.Entity<UsuarioGetAllView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("UsuarioGetAllView");

            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Calle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Curp)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.FechaNacimiento)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumeroInterior)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Vacante>(entity =>
        {
            entity.HasKey(e => e.IdVacante).HasName("PK__Vacante__A58A8FA890FD3DEB");

            entity.ToTable("Vacante");

            entity.Property(e => e.FechaLimite).HasColumnType("datetime");
            entity.Property(e => e.FechaPublicacion).HasColumnType("datetime");
            entity.Property(e => e.NombreVacante)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.UrlVacante)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.IdEstatusVacanteNavigation).WithMany(p => p.Vacantes)
                .HasForeignKey(d => d.IdEstatusVacante)
                .HasConstraintName("FK_IdEstatusVacante");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
