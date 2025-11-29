using Assignment_ef_3.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ef_3.Dbcontext
{
    internal class AirlineContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=airline;Trusted_Connection=true;TrustServerCertificate=true");


        }
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<RouteAssignment> RouteAssignments { get; set; }
        public AirlineContext(DbContextOptions<AirlineContext> options) : base(options) { }

        public AirlineContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Airline>().HasIndex(a => a.Name).IsUnique(false);


            modelBuilder.Entity<RouteAssignment>()
            .HasOne(r => r.Aircraft)
            .WithMany(a => a.RouteAssignments)
            .HasForeignKey(r => r.AircraftId);


            modelBuilder.Entity<RouteAssignment>()
            .HasOne(r => r.Route)
            .WithMany(rt => rt.RouteAssignments)
            .HasForeignKey(r => r.RouteId);
        }
    }
}
