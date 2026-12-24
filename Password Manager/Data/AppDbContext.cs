using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Password_Manager.Common;
using Password_Manager.Data.Entities;

namespace Password_Manager.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<UserSettings> UserSettings => Set<UserSettings>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connection = new SqliteConnectionStringBuilder
            {
                DataSource = AppPaths.DatabasePath
            };

            optionsBuilder.UseSqlite(connection.ToString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                // Compara el nombre sin distinguir mayúsculas
                entity.Property(u => u.Username).UseCollation("NOCASE");

                // No puede haber dos usuarios con el mismo nombre
                entity.HasIndex(u => u.Username).IsUnique();
            });

            modelBuilder.Entity<UserSettings>(entity =>
            {
                entity.HasKey(s => s.UserId);

                // Relación uno a uno: al borrar la cuenta se borran sus ajustes.
                entity.HasOne<User>()
                    .WithOne()
                    .HasForeignKey<UserSettings>(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
