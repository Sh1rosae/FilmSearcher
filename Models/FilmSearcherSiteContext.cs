using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FilmSearcher.Models
{
    public partial class FilmSearcherSiteContext : DbContext
    {

        public FilmSearcherSiteContext(DbContextOptions<FilmSearcherSiteContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Comment> Comments { get; set; }
        public virtual DbSet<Film> Films { get; set; }
        public virtual DbSet<Genre> Genres { get; set; }
        public virtual DbSet<GenresFilm> GenresFilms { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Selection> Selections { get; set; } = null!;
        public virtual DbSet<SelectionFilm> SelectionFilms { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Comments");

                entity.ToTable("Comment");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.HasOne(d => d.Film).WithMany(p => p.Comments)
                    .HasForeignKey(d => d.FilmId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Comments_Films");

                entity.HasOne(d => d.User).WithMany(p => p.Comments)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Comments_User");
            });

            modelBuilder.Entity<Film>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Films");

                entity.ToTable("Film");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Genres");

                entity.ToTable("Genre");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<GenresFilm>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("Genres-Films");

                entity.HasOne(d => d.Film).WithMany()
                    .HasForeignKey(d => d.FilmId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Genres-Films_Films");

                entity.HasOne(d => d.Genre).WithMany()
                    .HasForeignKey(d => d.GenreId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Genres-Films_Genres");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()       
                    .HasColumnName("ID");

                entity.Property(e => e.Email).HasMaxLength(50);
                entity.Property(e => e.Password).HasMaxLength(100);
                entity.Property(e => e.Username).HasMaxLength(50);
            });

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SelectionFilm>()
                .HasKey(sf => new { sf.SelectionId, sf.FilmId });

            modelBuilder.Entity<SelectionFilm>()
                .HasOne(sf => sf.Selection)
                .WithMany(s => s.SelectionFilms)
                .HasForeignKey(sf => sf.SelectionId);

            modelBuilder.Entity<SelectionFilm>()
                .HasOne(sf => sf.Film)
                .WithMany(f => f.SelectionFilms)  
                .HasForeignKey(sf => sf.FilmId);

            OnModelCreatingPartial(modelBuilder);

           
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
