using System;
using System.Collections.Generic;
using MiTiendaOnlineData;
using MiTiendaOnlineEntities.Entities;

using Microsoft.EntityFrameworkCore;

namespace MiTiendaOnlineData.Contexts;

public partial class StoreContext : DbContext
{
    public StoreContext()
    {
    }

    public StoreContext(DbContextOptions<StoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<PersonalProducto> PersonalProductos { get; set; }

    public virtual DbSet<PersonalTelefono> PersonalTelefonos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<TipoProducto> TipoProductos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso);

            entity.Property(e => e.IdPermiso)
                .ValueGeneratedNever()
                .HasColumnName("ID_Permiso");
            entity.Property(e => e.NombrePermiso)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nombre_Permiso");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.IdPersonal);

            entity.ToTable("Personal");

            entity.Property(e => e.IdPersonal)
                .ValueGeneratedNever()
                .HasColumnName("Id_Personal");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdJefe).HasColumnName("ID_Jefe");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.IdJefeNavigation).WithMany(p => p.InverseIdJefeNavigation)
                .HasForeignKey(d => d.IdJefe)
                .HasConstraintName("FK_Personal_Personal");

            entity.HasMany(d => d.IdPermisos).WithMany(p => p.IdPersonals)
                .UsingEntity<Dictionary<string, object>>(
                    "PersonalPermiso",
                    r => r.HasOne<Permiso>().WithMany()
                        .HasForeignKey("IdPermiso")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Personal_Permiso_Permiso"),
                    l => l.HasOne<Personal>().WithMany()
                        .HasForeignKey("IdPersonal")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Personal_Permiso"),
                    j =>
                    {
                        j.HasKey("IdPersonal", "IdPermiso");
                        j.ToTable("Personal_Permiso");
                    });
        });

        modelBuilder.Entity<PersonalProducto>(entity =>
        {
            entity.HasKey(e => e.IdProducto);

            entity.ToTable("Personal_Productos");

            entity.Property(e => e.IdProducto)
                .ValueGeneratedNever()
                .HasColumnName("Id_Producto");
            entity.Property(e => e.IdPersonal).HasColumnName("Id_Personal");

            entity.HasOne(d => d.IdPersonalNavigation).WithMany(p => p.PersonalProductos)
                .HasForeignKey(d => d.IdPersonal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Personal_Productos");
        });

        modelBuilder.Entity<PersonalTelefono>(entity =>
        {
            entity.HasKey(e => e.IdPersonal);

            entity.ToTable("Personal_Telefono");

            entity.Property(e => e.IdPersonal)
                .ValueGeneratedNever()
                .HasColumnName("Id_Personal");
            entity.Property(e => e.Telefono).HasMaxLength(50);

            entity.HasOne(d => d.IdPersonalNavigation).WithOne(p => p.PersonalTelefono)
                .HasForeignKey<PersonalTelefono>(d => d.IdPersonal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Personal_Telefono_Personal_Telefono");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto);

            entity.Property(e => e.IdProducto)
                .ValueGeneratedNever()
                .HasColumnName("ID_Producto");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Divisa).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.FechaEntrada)
                .HasColumnType("date")
                .HasColumnName("Fecha_Entrada");
            entity.Property(e => e.IdTipoProducto).HasColumnName("ID_Tipo_Producto");
            entity.Property(e => e.MonedaNacional)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Moneda_Nacional");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdTipoProductoNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdTipoProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Productos_TipoDeProducots");
        });

        modelBuilder.Entity<TipoProducto>(entity =>
        {
            entity.HasKey(e => e.IdTipoProducto);

            entity.ToTable("Tipo_Producto");

            entity.Property(e => e.IdTipoProducto)
                .ValueGeneratedNever()
                .HasColumnName("Id_Tipo_Producto");
            entity.Property(e => e.TipoProducto1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Tipo_Producto");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Correo);

            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Contraseña)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdPersonal).HasColumnName("ID_Personal");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPersonalNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdPersonal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuarios_Usuarios");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
