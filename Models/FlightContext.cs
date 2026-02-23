using Microsoft.EntityFrameworkCore;
using System;

namespace Flights.Models
{
    public class FlightContext : DbContext
    {
        public FlightContext(DbContextOptions<FlightContext> options)
            : base(options)
        { }

        public DbSet<Flight> Flights { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flight>().HasData(
                new Flight
                {
                    FlightId = 1,
                    FlightNumber = "UA3321",
                    FromCity = "Chicago",
                    ToCity = "New York",
                    Date = new DateTime(2026, 2, 15),
                    Price = 235
                },
                new Flight
                {
                    FlightId = 2,
                    FlightNumber = "QA1078",
                    FromCity = "Dubai",
                    ToCity = "London",
                    Date = new DateTime(2026, 3, 1),
                    Price = 590
                },
                new Flight
                {
                    FlightId = 3,
                    FlightNumber = "CA9087",
                    FromCity = "Hong Kong",
                    ToCity = "San Francisco",
                    Date = new DateTime(2026, 6, 15),
                    Price = 900
                }
            );
        }
    }
}