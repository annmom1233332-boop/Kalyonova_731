
using Microsoft.AspNetCore.Mvc.RazorPages;
using CinemaSite.Models;

namespace CinemaSite.Pages.Screenings
{
    public class IndexModel : PageModel
    {
        public List<Screening> Screenings { get; set; } = new List<Screening>();

        public void OnGet()
        {
            Screenings = new List<Screening>
            {
                new Screening
                {
                    Id = 1,
                    MovieTitle = "Дюна: Частина друга",
                    HallName = "Зал 1",
                    StartTime = DateTime.Today.AddDays(1).AddHours(18),
                    TicketPrice = 180m,
                    FreeSeats = 25
                },
                new Screening
                {
                    Id = 2,
                    MovieTitle = "Інтерстеллар",
                    HallName = "Зал 2",
                    StartTime = DateTime.Today.AddDays(1).AddHours(19),
                    TicketPrice = 150m,
                    FreeSeats = 0
                },
                new Screening
                {
                    Id = 3,
                    MovieTitle = "Аватар: Шлях води",
                    HallName = "Зал 3",
                    StartTime = DateTime.Today.AddDays(2).AddHours(16),
                    TicketPrice = 200m,
                    FreeSeats = 12
                },
                new Screening
                {
                    Id = 4,
                    MovieTitle = "Оппенгеймер",
                    HallName = "Зал 1",
                    StartTime = DateTime.Today.AddDays(2).AddHours(20),
                    TicketPrice = 170m,
                    FreeSeats = 8
                },
                new Screening
                {
                    Id = 5,
                    MovieTitle = "Корпорація монстрів",
                    HallName = "Зал 2",
                    StartTime = DateTime.Today.AddDays(3).AddHours(14),
                    TicketPrice = 130m,
                    FreeSeats = 30
                },
                new Screening
                {
                    Id = 6,
                    MovieTitle = "Початок",
                    HallName = "Зал 3",
                    StartTime = DateTime.Today.AddDays(3).AddHours(18),
                    TicketPrice = 160m,
                    FreeSeats = 0
                },
                new Screening
                {
                    Id = 7,
                    MovieTitle = "Вартові галактики",
                    HallName = "Зал 1",
                    StartTime = DateTime.Today.AddDays(4).AddHours(17),
                    TicketPrice = 155m,
                    FreeSeats = 14
                },
                new Screening
                {
                    Id = 8,
                    MovieTitle = "Коко",
                    HallName = "Зал 2",
                    StartTime = DateTime.Today.AddDays(4).AddHours(12),
                    TicketPrice = 140m,
                    FreeSeats = 5
                }
            };
        }
    }
}

