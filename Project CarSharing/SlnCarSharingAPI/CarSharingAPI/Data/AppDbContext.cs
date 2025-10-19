using CarSharingAPI.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CarSharingAPI.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Relatie Car - Borrowings
            builder.Entity<Borrowing>()
                .HasOne<Car>() // Borrowing heeft altijd een Car
                .WithMany()
                .HasForeignKey(b => b.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed voorbeelddata (optioneel)
            builder.Entity<Car>().HasData(
                new Car
                {
                    Id = 1,
                    Brand = "Audi",
                    Model = "A3",
                    Description = "In zeer goede staat",
                    Year = 2022,
                    Seats = 5,
                    FuelType = FuelType.Petrol,
                    Transmission = Transmission.Manual,
                    OwnerId = "00000000-0000-0000-0000-000000000001"
                }
            );
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }
    }
}
