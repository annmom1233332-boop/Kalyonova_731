using System;
using System.Linq;
using System.Threading.Tasks;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings
{
    public class CreateModel : PageModel
    {
        private readonly CinemaDbContext _context;

        public CreateModel(CinemaDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Screening Screening { get; set; } = new()
        {
            StartTime = DateTime.Today.AddDays(1).AddHours(18),
            TicketPrice = 150m,
            FreeSeats = 50
        };

        public SelectList Halls { get; set; } = null!;

        public async Task OnGetAsync()
        {
            await LoadHalls();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Screening.StartTime < DateTime.Now)
            {
                ModelState.AddModelError(
                    "Screening.StartTime",
                    "Дата та час сеансу не можуть бути в минулому.");
            }

            bool duplicate = await _context.Screenings.AnyAsync(s =>
                s.HallId == Screening.HallId &&
                s.StartTime == Screening.StartTime);

            if (duplicate)
            {
                ModelState.AddModelError(
                    "Screening.StartTime",
                    "У цьому кінозалі вже заплановано сеанс на цей час.");
            }

            if (!ModelState.IsValid)
            {
                await LoadHalls();
                return Page();
            }

            _context.Screenings.Add(Screening);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Кінопоказ успішно додано.";

            return RedirectToPage("Index");
        }

        private async Task LoadHalls()
        {
            var halls = await _context.Halls
                .OrderBy(h => h.Name)
                .ToListAsync();

            Halls = new SelectList(halls, "Id", "Name");
        }
    }
}