using Microsoft.EntityFrameworkCore;
using SSSM.Data.Entities;
using System;
 

namespace SSSM.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

       public DbSet<Role> Roles { get; set; }
       public DbSet<HouseType> HouseTypes { get; set; }
       public DbSet<UserRole> UserRoles { get; set; }
       public DbSet<User> Users{ get; set; }
       public DbSet<Society> Societies{ get; set; }
       public DbSet<House> Houses{ get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Super Admin" },
                new Role { Id = 2, Name = "Admin" },
                new Role { Id = 3, Name = "Owner" },
                new Role { Id = 4, Name = "Tenant" });

            modelBuilder.Entity<User>().HasData(
               new User { Id = 1, Name = "Anil", Email = "anil@gmail.com",  Password = "123" },
               new User { Id = 2, Name = "Shreya", Email = "shreya@gmail.com",  Password = "123" },
               new User { Id = 3, Name = "Aditee", Email = "aditee@gmail.com", Password = "123" },
               new User { Id = 4, Name = "Rohit", Email = "rohit@gmail.com",  Password = "123" });

            modelBuilder.Entity<UserRole>().HasData(
              new UserRole { Id = 1, UserId = 1, RoleId = 1 },
              new UserRole { Id = 2, UserId = 2, RoleId = 2 },
              new UserRole { Id = 3, UserId = 3, RoleId = 3 },
              new UserRole { Id = 4, UserId = 4, RoleId = 4 });
        }
    }

}


    

