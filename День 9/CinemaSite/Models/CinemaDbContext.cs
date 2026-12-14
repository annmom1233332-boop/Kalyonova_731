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
        public DbSet<TicketBooking> TicketBookings => Set<TicketBooking>();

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

            modelBuilder.Entity<TicketBooking>(entity =>
            {
                entity.HasOne(b => b.Screening)
                    .WithMany()
                    .HasForeignKey(b => b.ScreeningId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Hall>().HasData(
                new Hall { Id = 1, Name = "Зал 1 (IMAX)", Seats = 120, Is3D = true },
                new Hall { Id = 2, Name = "Зал 2", Seats = 90, Is3D = false },
                new Hall { Id = 3, Name = "Зал 3 (3D)", Seats = 60, Is3D = true }
            );

            modelBuilder.Entity<Screening>().HasData(
                new Screening { Id = 1, MovieTitle = "Дюна: Частина друга", StartTime = new DateTime(2026, 12, 15, 11, 0, 0), TicketPrice = 180m, FreeSeats = 95, HallId = 1 },
                new Screening { Id = 2, MovieTitle = "Інтерстеллар", StartTime = new DateTime(2026, 12, 15, 14, 0, 0), TicketPrice = 160m, FreeSeats = 40, HallId = 1 },
                new Screening { Id = 3, MovieTitle = "Оппенгеймер", StartTime = new DateTime(2026, 12, 15, 17, 0, 0), TicketPrice = 170m, FreeSeats = 0, HallId = 1 },
                new Screening { Id = 4, MovieTitle = "Мавка. Лісова пісня", StartTime = new DateTime(2026, 12, 15, 12, 0, 0), TicketPrice = 130m, FreeSeats = 75, HallId = 2 },
                new Screening { Id = 5, MovieTitle = "Початок", StartTime = new DateTime(2026, 12, 15, 15, 0, 0), TicketPrice = 150m, FreeSeats = 32, HallId = 2 },
                new Screening { Id = 6, MovieTitle = "Люксембург, Люксембург", StartTime = new DateTime(2026, 12, 15, 18, 0, 0), TicketPrice = 140m, FreeSeats = 18, HallId = 2 },
                new Screening { Id = 7, MovieTitle = "Аватар: Шлях води", StartTime = new DateTime(2026, 12, 15, 11, 30, 0), TicketPrice = 200m, FreeSeats = 50, HallId = 3 },
                new Screening { Id = 8, MovieTitle = "Доктор Стрендж", StartTime = new DateTime(2026, 12, 15, 14, 30, 0), TicketPrice = 175m, FreeSeats = 12, HallId = 3 },
                new Screening { Id = 9, MovieTitle = "Топ Ґан: Меверік", StartTime = new DateTime(2026, 12, 15, 17, 30, 0), TicketPrice = 165m, FreeSeats = 25, HallId = 3 },
                new Screening { Id = 10, MovieTitle = "Бетмен", StartTime = new DateTime(2026, 12, 16, 10, 0, 0), TicketPrice = 190m, FreeSeats = 110, HallId = 1 },
                new Screening { Id = 11, MovieTitle = "Темний лицар", StartTime = new DateTime(2026, 12, 16, 13, 0, 0), TicketPrice = 185m, FreeSeats = 64, HallId = 1 },
                new Screening { Id = 12, MovieTitle = "Джокер", StartTime = new DateTime(2026, 12, 16, 12, 0, 0), TicketPrice = 155m, FreeSeats = 44, HallId = 2 },
                new Screening { Id = 13, MovieTitle = "Матриця", StartTime = new DateTime(2026, 12, 16, 15, 0, 0), TicketPrice = 145m, FreeSeats = 29, HallId = 2 },
                new Screening { Id = 14, MovieTitle = "Вартові Галактики 3", StartTime = new DateTime(2026, 12, 16, 14, 0, 0), TicketPrice = 195m, FreeSeats = 38, HallId = 3 },
                new Screening { Id = 15, MovieTitle = "Гладіатор II", StartTime = new DateTime(2026, 12, 17, 16, 0, 0), TicketPrice = 210m, FreeSeats = 88, HallId = 1 }
            );
        }
    }
}