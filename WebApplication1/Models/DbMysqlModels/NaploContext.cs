using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WebApplication1.Models.DbMysqlModels;

public partial class NaploContext : DbContext
{
    public NaploContext()
    {
    }

    public NaploContext(DbContextOptions<NaploContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Naplo> Naplos { get; set; }

    public virtual DbSet<Telepule> Telepules { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=naplo;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8_hungarian_ci")
            .HasCharSet("utf8");

        modelBuilder.Entity<Naplo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("naplo")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(3)")
                .HasColumnName("id");
            entity.Property(e => e.Datum).HasColumnName("datum");
            entity.Property(e => e.Ido)
                .HasMaxLength(6)
                .HasColumnName("ido");
            entity.Property(e => e.Intenzitas)
                .HasPrecision(2, 1)
                .HasColumnName("intenzitas");
            entity.Property(e => e.Magnitudo)
                .HasPrecision(2)
                .HasColumnName("magnitudo");
            entity.Property(e => e.Telepid)
                .HasColumnType("int(3)")
                .HasColumnName("telepid");
        });

        modelBuilder.Entity<Telepule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("telepules")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(3)")
                .HasColumnName("id");
            entity.Property(e => e.Nev)
                .HasMaxLength(16)
                .HasColumnName("nev");
            entity.Property(e => e.Varmegye)
                .HasMaxLength(22)
                .HasColumnName("varmegye");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
