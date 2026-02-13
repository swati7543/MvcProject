using Microsoft.EntityFrameworkCore;

namespace MvcProject.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<State> state { get; init; }
        public DbSet<Student> student { get; init; }

        public DbSet<Employee> Employee { get; init; }

        public DbSet<City> city { get; init; }

    }
}
