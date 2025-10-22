using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace NotesApp.Models;

public partial class DbnotesContext : DbContext
{
    public DbnotesContext()
    {
    }

    public DbnotesContext(DbContextOptions<DbnotesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Car> Cars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=localhost\\MSSQLSERVER02;Database=DBNotes;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.IdBrand).HasName("PK__BRAND__662A66590B7707BB");

            entity.ToTable("BRAND");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(e => e.IdCar).HasName("PK__CAR__0FA7805870CBD3D4");

            entity.ToTable("CAR");

            entity.Property(e => e.Model)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Year)
                .HasMaxLength(60)
                .IsUnicode(false);

            entity.HasOne(d => d.oBrand).WithMany(p => p.Cars)
                .HasForeignKey(d => d.IdBrand)
                .HasConstraintName("FK_Brand");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
