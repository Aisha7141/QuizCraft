using Microsoft.EntityFrameworkCore; //imports Entity Framework Core functionality needed for database operations.

namespace QuizCraft.Api.Models
{
    public class SpillDbContext : DbContext // SpillDbContext inherits from Dbcontext
    {
        // Constructor that takes DbContextOptions and passes them to the base class constructor.
        public SpillDbContext(DbContextOptions<SpillDbContext> options) : base(options)
        {
        }

        // "=> Set<T>()" instead of "{ get; set; }" removes the nullable warnings (CS8618) without changing the database.
        public virtual DbSet<FlashCard> Spill => Set<FlashCard>();

        public virtual DbSet<Quiz> Quiz => Set<Quiz>();

        public virtual DbSet<FillInBlank> FillInBlanks => Set<FillInBlank>();

        public virtual DbSet<SortMatch> SortMatches => Set<SortMatch>();

        public virtual DbSet<Material> Materials => Set<Material>();

        public virtual DbSet<Tag> Tags => Set<Tag>();

        public virtual DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // The table names below match the tables created by the InitialSpill migration.
            modelBuilder.Entity<FlashCard>().ToTable("Spill");
            modelBuilder.Entity<Quiz>().ToTable("Quiz");
            modelBuilder.Entity<FillInBlank>().ToTable("FillInBlanks");
            modelBuilder.Entity<SortMatch>().ToTable("SortMatches");
            modelBuilder.Entity<Material>().ToTable("Materials");

            // Many-to-many: Quiz <-> Tag through the join table "QuizTag".
            // Deleting a quiz or a tag only removes the link rows, never the other side.
            modelBuilder.Entity<Quiz>()
                .HasMany(quiz => quiz.Tags)
                .WithMany(tag => tag.Quizzes)
                .UsingEntity(join => join.ToTable("QuizTag"));

            // Two tags can't have the same name.
            modelBuilder.Entity<Tag>()
                .HasIndex(tag => tag.Name)
                .IsUnique();

            // Progress queries always look up attempts by user and module.
            modelBuilder.Entity<QuizAttempt>()
                .HasIndex(attempt => new { attempt.UserId, attempt.Module });
        }
    }
}
