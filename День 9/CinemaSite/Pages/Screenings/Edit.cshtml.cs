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

        public SelectList HallOptions { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var screening = await _context.Screenings
                .FirstOrDefaultAsync(s => s.Id == id);

            if (screening == null)
            {
                return NotFound();
            }

            Screening = screening;
            await LoadHallsAsync(Screening.HallId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadHallsAsync(Screening.HallId);
                return Page();
            }

            var existing = await _context.Screenings
                .FirstOrDefaultAsync(s => s.Id == Screening.Id);

            if (existing == null)
            {
                return NotFound();
            }

            existing.MovieTitle = Screening.MovieTitle;
            existing.HallId = Screening.HallId;
            existing.StartTime = Screening.StartTime;
            existing.TicketPrice = Screening.TicketPrice;
            existing.FreeSeats = Screening.FreeSeats;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Message"] = "Зміни до сеансу успішно збережено.";
                return RedirectToPage("./Index");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Не вдалося зберегти зміни. Можливо, у цьому залі вже є сеанс на такий самий час.");
                await LoadHallsAsync(Screening.HallId);
                return Page();
            }
        }

        private async Task LoadHallsAsync(int? selectedHallId = null)
        {
            var halls = await _context.Halls
                .AsNoTracking()
                .OrderBy(h => h.Name)
                .ToListAsync();

            HallOptions = new SelectList(halls, "Id", "Name", selectedHallId);
        }
    }
}