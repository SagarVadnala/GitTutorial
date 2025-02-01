using Microsoft.EntityFrameworkCore;

namespace TodoProject.Domain
{
    // EF - Code First Approach 
    // Database First Approach
    // Migrations  
    // POCO Classes

    public class TodoDbContext : DbContext
    {

        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
        {
            
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
      
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TodoDbContext).Assembly);
        }

        public DbSet<Todos> Todos { get; set; }

        public DbSet<User> Users { get; set; }  
    }
}
