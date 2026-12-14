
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
    public class EditModel : PageModel
    {
        private readonly CinemaDbContext _context;

        public EditModel(CinemaDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Screening Screening { get; set; } = new();

        public SelectList Halls { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var screening = await _context.Screenings.FindAsync(id);

            if (screening == null)
                return NotFound();

            Screening = screening;
            await LoadHalls();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (id != Screening.Id)
                return BadRequest();

            var existing = await _context.Screenings.FindAsync(id);

            if (existing == null)
                return NotFound();

            bool duplicate = await _context.Screenings.AnyAsync(s =>
                s.Id != id &&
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

            existing.MovieTitle = Screening.MovieTitle;
            existing.HallId = Screening.HallId;
            existing.StartTime = Screening.StartTime;
            existing.TicketPrice = Screening.TicketPrice;
            existing.FreeSeats = Screening.FreeSeats;

            await _context.SaveChangesAsync();

            TempData["Message"] = "Кінопоказ успішно відредаговано.";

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
