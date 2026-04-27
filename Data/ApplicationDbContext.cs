using BeFit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
      public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
      { 

      }

        public DbSet<ExerciseTypes> ExerciseTypes { get; set; }
        public DbSet<TrainingSessions> TrainingSessions { get; set; }
        public DbSet<ExerciseEntries> ExerciseEntries { get; set; }
        
    }
}
