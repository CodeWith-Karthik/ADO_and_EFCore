using EFCore_API.Model;
using EFCore_API.ModelConfiguration;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> dbContext) : base(dbContext)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information)
                          .EnableSensitiveDataLogging()
                          .EnableDetailedErrors();
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfiguration(new StaffConfiguration());
            modelBuilder.ApplyConfiguration(new StaffDetailsConfiguration());
            modelBuilder.ApplyConfiguration(new EventConfiguration());
            modelBuilder.ApplyConfiguration(new StudentEventConfiguration());
            modelBuilder.ApplyConfiguration(new StaffEventConfiguration());
        }

        public DbSet<Department> Department { get; set; }

        public DbSet<Student> Student { get; set; }

        public DbSet<Staff> Staff { get; set; }

        public DbSet<StaffDetails> StaffDetails { get; set; }

        public DbSet<Event> Event { get; set; }

        public DbSet<StudentEvent> StudentEvent { get; set; }

        public DbSet<StaffEvent> StaffEvent { get; set; }
    }
}
