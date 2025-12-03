using DiaryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry
                {
                    Id = 1,
                    Title = "First Entry",
                    Content = "This is my first diary entry.",
                    Created = new DateTime(2025, 11, 16)
                },
                new DiaryEntry
                {
                    Id = 2,
                    Title = "Second Entry",
                    Content = "This is my second diary entry.",
                    Created = new DateTime(2025, 11, 16)
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "Third Entry",
                    Content = "This is my third diary entry.",
                    Created = new DateTime(2025, 11, 16)
                }
                );
        }

        //Four steps to add a table
        //1. Create a model class in the Models folder
        //2. Add a DbSet<T> property to the ApplicationDbContext
        //3. Create a migration add-migration MigrationName
        //4. Update the database update-database
    }
}
