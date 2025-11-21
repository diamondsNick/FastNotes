using FastNotes.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FastNotes.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.ID)
                    .HasName("PK_Users");
                entity.HasMany(e => e.Notes)
                    .WithOne(n => n.User)
                    .HasForeignKey(n => n.UserID)
                    .HasConstraintName("FK_UserID_Notes");
            });

            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(e => e.ID)
                    .HasName("PK_Notes");
                entity.HasIndex(e => e.UserID)
                    .HasDatabaseName("IX_Notes_UserID");
                entity.Property(e => e.Name)
                    .HasMaxLength(200);
            });
        }
    }
}
