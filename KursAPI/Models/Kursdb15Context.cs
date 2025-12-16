using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KursAPI.Models
{

    public partial class Kursdb15Context : DbContext
    {
        public Kursdb15Context()
        {
            Database.EnsureCreated();
        }

        public Kursdb15Context(DbContextOptions<Kursdb15Context> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        public virtual DbSet<AbonimentnieKartochki> AbonimentnieKartochkis { get; set; }

        public virtual DbSet<Editions> Editions { get; set; }

        public virtual DbSet<KatalogItem> KatalogItems { get; set; }

        public virtual DbSet<VidachaItem> VidachaItems { get; set; }
        public virtual DbSet<Person> Persons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("Admin");
                entity.Property(e => e.Email)
                    .HasMaxLength(50)
                    .IsUnicode(true);
                entity.Property(e => e.Password)
                    .HasMaxLength(2000)
                    .IsUnicode(false);
            });
            modelBuilder.Entity<AbonimentnieKartochki>(entity =>
            {
                entity.HasKey(e => e.EditionId);

                entity.ToTable("AbonimentnieKartochki");

                entity.Property(e => e.EditionId).ValueGeneratedNever();

                entity.HasOne(d => d.Edition).WithOne(p => p.AbonimentnieKartochki)
                    .HasForeignKey<AbonimentnieKartochki>(d => d.EditionId)
                    .HasConstraintName("FK_AbonimentnieKartochki_Editions");
            });

            modelBuilder.Entity<Editions>(entity =>
            {
                entity.HasKey(e => e.EditionId);

                entity.ToTable("Editions");

                entity.Property(e => e.Address)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.Email)
                    .HasMaxLength(30)
                    .IsUnicode(false);
                entity.Property(e => e.FirstName)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.LastName)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.Phone)
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<KatalogItem>(entity =>
            {
                entity.HasKey(e => e.IdItema);

                entity.ToTable("KatalogItem");

                entity.Property(e => e.Warehouse)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Genre)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.Publisher)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Title)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VidachaItem>(entity =>
            {
                entity.ToTable("VidachaItem");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.EditionId).HasColumnName("editionId");
                entity.Property(e => e.DataVidachi).HasColumnName("dataVidachi");
                entity.Property(e => e.DataVozvrata).HasColumnName("dataVozvrata");
                entity.Property(e => e.IdItema).HasColumnName("idItem");

                entity.HasOne(d => d.Edition).WithMany(p => p.VidachaItems)
                    .HasForeignKey(d => d.EditionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_VidachaItema_Editions");

                entity.HasOne(d => d.IdItemNavigation).WithMany(p => p.VidachaItems)
                    .HasForeignKey(d => d.IdItema)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_VidachaItem_KatalogItem");
            });

            OnModelCreatingPartial(modelBuilder);
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
