using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Integracion.Models;

public partial class IntegracionDbContext : DbContext
{
    public IntegracionDbContext()
    {
    }

    public IntegracionDbContext(DbContextOptions<IntegracionDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DatosTutor> DatosTutors { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Pasaporte> Pasaportes { get; set; }

    public virtual DbSet<Solicitud> Solicituds { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DatosTutor>(entity =>
        {
            entity.HasKey(e => e.TutNumero).HasName("PK__DATOS_TU__0C551CE7D3A9D76F");

            entity.ToTable("DATOS_TUTOR");

            entity.Property(e => e.TutNumero).HasColumnName("TUT_NUMERO");
            entity.Property(e => e.SolNumero).HasColumnName("SOL_NUMERO");
            entity.Property(e => e.TutApellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TUT_APELLIDO");
            entity.Property(e => e.TutCartaAutorizacion).HasColumnName("TUT_CARTA_AUTORIZACION");
            entity.Property(e => e.TutDireccion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TUT_DIRECCION");
            entity.Property(e => e.TutFechaNacimiento).HasColumnName("TUT_FECHA_NACIMIENTO");
            entity.Property(e => e.TutNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TUT_NOMBRE");
            entity.Property(e => e.TutPaisNacimiento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TUT_PAIS_NACIMIENTO");

            entity.HasOne(d => d.SolNumeroNavigation).WithMany(p => p.DatosTutors)
                .HasForeignKey(d => d.SolNumero)
                .HasConstraintName("FK__DATOS_TUT__SOL_N__2C3393D0");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.EmpNum).HasName("PK__EMPLEADO__2D5BB15A248BD7EA");

            entity.ToTable("EMPLEADO");

            entity.Property(e => e.EmpNum).HasColumnName("EMP_NUM");
            entity.Property(e => e.EmpApellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMP_APELLIDO");
            entity.Property(e => e.EmpCedula)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EMP_CEDULA");
            entity.Property(e => e.EmpClave)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMP_CLAVE");
            entity.Property(e => e.EmpFechaIngreso).HasColumnName("EMP_FECHA_INGRESO");
            entity.Property(e => e.EmpNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMP_NOMBRE");
            entity.Property(e => e.EmpRol)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMP_ROL");
            entity.Property(e => e.EmpSexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("EMP_SEXO");
            entity.Property(e => e.EmpUsuario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMP_USUARIO");
        });

        modelBuilder.Entity<Pasaporte>(entity =>
        {
            entity.HasKey(e => e.PasNumero).HasName("PK__PASAPORT__D54C6098D0A9ED85");

            entity.ToTable("PASAPORTE");

            entity.Property(e => e.PasNumero).HasColumnName("PAS_NUMERO");
            entity.Property(e => e.PasCodigoPais)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PAS_CODIGO_PAIS");
            entity.Property(e => e.PasEstado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PAS_ESTADO");
            entity.Property(e => e.PasFechaExpedicion).HasColumnName("PAS_FECHA_EXPEDICION");
            entity.Property(e => e.PasFechaExpiracion).HasColumnName("PAS_FECHA_EXPIRACION");
            entity.Property(e => e.PasFirma).HasColumnName("PAS_FIRMA");
            entity.Property(e => e.PasNacionalidad)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PAS_NACIONALIDAD");
            entity.Property(e => e.SolNumero).HasColumnName("SOL_NUMERO");
            entity.Property(e => e.UsuNum).HasColumnName("USU_NUM");

            entity.HasOne(d => d.SolNumeroNavigation).WithMany(p => p.Pasaportes)
                .HasForeignKey(d => d.SolNumero)
                .HasConstraintName("FK__PASAPORTE__SOL_N__2F10007B");

            entity.HasOne(d => d.UsuNumNavigation).WithMany(p => p.Pasaportes)
                .HasForeignKey(d => d.UsuNum)
                .HasConstraintName("FK__PASAPORTE__USU_N__300424B4");
        });

        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.HasKey(e => e.SolNumero).HasName("PK__SOLICITU__27CF0756C49DD43E");

            entity.ToTable("SOLICITUD");

            entity.Property(e => e.SolNumero).HasColumnName("SOL_NUMERO");
            entity.Property(e => e.EmpNum).HasColumnName("EMP_NUM");
            entity.Property(e => e.SolActaNac).HasColumnName("SOL_ACTA_NAC");
            entity.Property(e => e.SolApellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SOL_APELLIDO");
            entity.Property(e => e.SolCedula)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SOL_CEDULA");
            entity.Property(e => e.SolCorreo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SOL_CORREO");
            entity.Property(e => e.SolDireccion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("SOL_DIRECCION");
            entity.Property(e => e.SolEstado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SOL_ESTADO");
            entity.Property(e => e.SolFechaNacimiento).HasColumnName("SOL_FECHA_NACIMIENTO");
            entity.Property(e => e.SolFoto).HasColumnName("SOL_FOTO");
            entity.Property(e => e.SolFotoCedula).HasColumnName("SOL_FOTO_CEDULA");
            entity.Property(e => e.SolLugarNacimiento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SOL_LUGAR_NACIMIENTO");
            entity.Property(e => e.SolMotivoRenovacion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("SOL_MOTIVO_RENOVACION");
            entity.Property(e => e.SolNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SOL_NOMBRE");
            entity.Property(e => e.SolOficina)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SOL_OFICINA");
            entity.Property(e => e.SolPaisNacimiento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SOL_PAIS_NACIMIENTO");
            entity.Property(e => e.SolRazon)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("SOL_RAZON");
            entity.Property(e => e.SolSexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SOL_SEXO");
            entity.Property(e => e.SolTelefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SOL_TELEFONO");
            entity.Property(e => e.SolTipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SOL_TIPO");
            entity.Property(e => e.UsuNum).HasColumnName("USU_NUM");

            entity.HasOne(d => d.EmpNumNavigation).WithMany(p => p.Solicituds)
                .HasForeignKey(d => d.EmpNum)
                .HasConstraintName("FK__SOLICITUD__EMP_N__29572725");

            entity.HasOne(d => d.UsuNumNavigation).WithMany(p => p.Solicituds)
                .HasForeignKey(d => d.UsuNum)
                .HasConstraintName("FK__SOLICITUD__USU_N__286302EC");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuNum).HasName("PK__USUARIO__BD23095827045E6B");

            entity.ToTable("USUARIO");

            entity.Property(e => e.UsuNum).HasColumnName("USU_NUM");
            entity.Property(e => e.UsuApellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USU_APELLIDO");
            entity.Property(e => e.UsuCedula)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USU_CEDULA");
            entity.Property(e => e.UsuClave)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USU_CLAVE");
            entity.Property(e => e.UsuNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USU_NOMBRE");
            entity.Property(e => e.UsuSexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("USU_SEXO");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
