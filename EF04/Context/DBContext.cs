using EF04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;


namespace EF03Demo.Context
{
    public class EmployeeDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.; database=EmployeeDBG01; trusted_connection=True; TrustServerCertificate=True")
                .UseLazyLoadingProxies();
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .HasDiscriminator<string>("EmployeeType")
                .HasValue<FullTimeEmployee>("FullTime")
                .HasValue<PartTimeEmployee>("PartTime");

            //TPT

            //modelBuilder.Entity<FullTimeEmployee>().ToTable("FullTimeEmployee");
            //modelBuilder.Entity<PartTimeEmployee>().ToTable("PartTimeEmployee");

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Employee> employees { get; set; }
        public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }

    }
}
