using System;
using System.Collections.Generic;
using System.Linq;

namespace CinemaSite.Models
{
    public static class ScreeningStore
    {
        private static List<Screening> screenings = new List<Screening>
        {
            new Screening
            {
                Id = 1,
                MovieTitle = "Дюна: Частина друга",
                HallId = 1,
                StartTime = DateTime.Today.AddDays(1).AddHours(18),
                TicketPrice = 180m,
                FreeSeats = 25
            },
            new Screening
            {
                Id = 2,
                MovieTitle = "Інтерстеллар",
                HallId = 2,
                StartTime = DateTime.Today.AddDays(1).AddHours(19),
                TicketPrice = 150m,
                FreeSeats = 0
            },
            new Screening
            {
                Id = 3,
                MovieTitle = "Аватар: Шлях води",
                HallId = 3,
                StartTime = DateTime.Today.AddDays(2).AddHours(16),
                TicketPrice = 200m,
                FreeSeats = 12
            },
            new Screening
            {
                Id = 4,
                MovieTitle = "Оппенгеймер",
                HallId = 1,
                StartTime = DateTime.Today.AddDays(2).AddHours(20),
                TicketPrice = 170m,
                FreeSeats = 8
            },
            new Screening
            {
                Id = 5,
                MovieTitle = "Корпорація монстрів",
                HallId = 2,
                StartTime = DateTime.Today.AddDays(3).AddHours(14),
                TicketPrice = 130m,
                FreeSeats = 30
            },
            new Screening
            {
                Id = 6,
                MovieTitle = "Початок",
                HallId = 3,
                StartTime = DateTime.Today.AddDays(3).AddHours(18),
                TicketPrice = 160m,
                FreeSeats = 0
            },
            new Screening
            {
                Id = 7,
                MovieTitle = "Вартові галактики",
                HallId = 1,
                StartTime = DateTime.Today.AddDays(4).AddHours(17),
                TicketPrice = 155m,
                FreeSeats = 14
            },
            new Screening
            {
                Id = 8,
                MovieTitle = "Коко",
                HallId = 2,
                StartTime = DateTime.Today.AddDays(4).AddHours(12),
                TicketPrice = 140m,
                FreeSeats = 5
            }
        };

        public static List<Screening> GetAll()
        {
            return screenings;
        }

        public static Screening? Find(int id)
        {
            return screenings.FirstOrDefault(s => s.Id == id);
        }

        public static void Add(Screening screening)
        {
            screening.Id = screenings.Count == 0
                ? 1
                : screenings.Max(s => s.Id) + 1;

            screenings.Add(screening);
        }

        public static bool Remove(int id)
        {
            Screening? screening = Find(id);

            if (screening == null)
            {
                return false;
            }

            screenings.Remove(screening);
            return true;
        }
    }
}