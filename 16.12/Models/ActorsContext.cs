using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FimlsActorsEF.Models;

public partial class ActorsContext : DbContext
{
    public ActorsContext()
    {
    }

    public ActorsContext(DbContextOptions<ActorsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actor> Actors { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localDb)\\MSSQLLocalDb;Database=Actors;Trusted_Connection=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actor>(entity =>
        {
            entity.HasKey(e => e.ActorId).HasName("PK__Actors__57B3EA2BC465B779");

            entity.Property(e => e.ActorId).HasColumnName("ActorID");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasMany(d => d.Movies).WithMany(p => p.Actors)
                .UsingEntity<Dictionary<string, object>>(
                    "ActorsMovie",
                    r => r.HasOne<Movie>().WithMany()
                        .HasForeignKey("MovieId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Actors_Mo__Movie__3B75D760"),
                    l => l.HasOne<Actor>().WithMany()
                        .HasForeignKey("ActorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Actors_Mo__Actor__3A81B327"),
                    j =>
                    {
                        j.HasKey("ActorId", "MovieId").HasName("PK__Actors_M__E30EC36820D34D47");
                        j.ToTable("Actors_Movies");
                        j.IndexerProperty<int>("ActorId").HasColumnName("ActorID");
                        j.IndexerProperty<int>("MovieId").HasColumnName("MovieID");
                    });
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.MovieId).HasName("PK__Movies__4BD2943A66179326");

            entity.Property(e => e.MovieId).HasColumnName("MovieID");
            entity.Property(e => e.MovieTitle)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
