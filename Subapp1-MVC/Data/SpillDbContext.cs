using Microsoft.EntityFrameworkCore; //imports Entity Framework Core functionality needed for database operations.

namespace WebApp.Models
{
    public class SpillDbContext : DbContext // SpillDbContext inherits from Dbcontext
    {
        // Constructor that takes DbContextOptions and passes them to the base class constructor.
        public SpillDbContext(DbContextOptions<SpillDbContext> options) : base(options)
        {
            //Database.EnsureCreated(); // Ensures that the database is created if it does not exist.
        }

        public virtual DbSet<FlashCard> Spill { get; set; }

        public virtual DbSet<Quiz> Quiz { get; set; }

        public virtual DbSet<FillInBlank> FillInBlanks { get; set; }

        public virtual DbSet<SortMatch> SortMatches {get; set; }

        public virtual DbSet<Material> Materials { get; set; }

        public virtual DbSet<Tag> Tags { get; set; }

        public virtual DbSet<QuizAttempt> QuizAttempts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Quiz>()
                .HasMany(quiz => quiz.Tags)
                .WithMany(tag => tag.Quizzes)
                .UsingEntity(join => join.ToTable("QuizTag"));

            modelBuilder.Entity<Tag>()
                .HasIndex(tag => tag.Name)
                .IsUnique();

            modelBuilder.Entity<QuizAttempt>()
                .HasIndex(attempt => new { attempt.UserId, attempt.Module });
        }
    }
}