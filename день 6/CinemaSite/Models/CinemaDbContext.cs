using System;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Models
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hall> Halls => Set<Hall>();
        public DbSet<Screening> Screenings => Set<Screening>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Screening>()
                .Property(s => s.TicketPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Screening>()
                .HasOne(s => s.Hall)
                .WithMany(h => h.Screenings)
                .HasForeignKey(s => s.HallId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Screening>()
                .HasIndex(s => new { s.HallId, s.StartTime })
                .IsUnique();

            modelBuilder.Entity<Hall>().HasData(
                new Hall { Id = 1, Name = "Зал 1 (IMAX)", Seats = 120, Is3D = true },
                new Hall { Id = 2, Name = "Зал 2", Seats = 90, Is3D = false },
                new Hall { Id = 3, Name = "Зал 3 (3D)", Seats = 60, Is3D = true }
            );

            var baseDate = new DateTime(2026, 12, 15, 10, 0, 0);

            modelBuilder.Entity<Screening>().HasData(
                new Screening { Id = 1, MovieTitle = "Дюна: Частина друга", StartTime = baseDate.AddHours(1), TicketPrice = 180m, FreeSeats = 95, HallId = 1 },
                new Screening { Id = 2, MovieTitle = "Інтерстеллар", StartTime = baseDate.AddHours(4), TicketPrice = 160m, FreeSeats = 40, HallId = 1 },
                new Screening { Id = 3, MovieTitle = "Оппенгеймер", StartTime = baseDate.AddHours(7), TicketPrice = 170m, FreeSeats = 0, HallId = 1 },
                new Screening { Id = 4, MovieTitle = "Мавка. Лісова пісня", StartTime = baseDate.AddHours(2), TicketPrice = 130m, FreeSeats = 75, HallId = 2 },
                new Screening { Id = 5, MovieTitle = "Початок", StartTime = baseDate.AddHours(5), TicketPrice = 150m, FreeSeats = 32, HallId = 2 },
                new Screening { Id = 6, MovieTitle = "Люксембург, Люксембург", StartTime = baseDate.AddHours(8), TicketPrice = 140m, FreeSeats = 18, HallId = 2 },
                new Screening { Id = 7, MovieTitle = "Аватар: Шлях води", StartTime = baseDate.AddHours(1.5), TicketPrice = 200m, FreeSeats = 50, HallId = 3 },
                new Screening { Id = 8, MovieTitle = "Доктор Стрендж", StartTime = baseDate.AddHours(4.5), TicketPrice = 175m, FreeSeats = 12, HallId = 3 },
                new Screening { Id = 9, MovieTitle = "Топ Ґан: Меверік", StartTime = baseDate.AddHours(7.5), TicketPrice = 165m, FreeSeats = 25, HallId = 3 },
                new Screening { Id = 10, MovieTitle = "Бетмен", StartTime = baseDate.AddDays(1), TicketPrice = 190m, FreeSeats = 110, HallId = 1 }
            );
        }
    }
}