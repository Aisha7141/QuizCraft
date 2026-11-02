using Microsoft.EntityFrameworkCore; //imports Entity Framework Core functionality needed for database operations.

namespace QuizCraft.Api.Models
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
    }
}