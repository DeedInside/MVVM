
using Microsoft.EntityFrameworkCore;
using MVVM.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MVVM.Data
{
    internal class ApplicationContext: DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; } 

        public ApplicationContext()
        {
            //Database.EnsureDeleted();

            if(Database.EnsureCreated())
            {

            }
            else 
            {
                
            }
            Roles.Load();
            Users.Load();
            Products.Load();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MVVMdb;Trusted_Connection=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            Role user = new Role()
            {
                Id = 1,
                Name = "user"
            };
            Role meneger = new Role()
            {
                Id = 2,
                Name = "meneger"
            };
            Role admin = new Role()
            {
                Id = 3,
                Name = "admin"
            };

            modelBuilder.Entity<Role>().HasData(admin, meneger, user);
        }
    }
}
