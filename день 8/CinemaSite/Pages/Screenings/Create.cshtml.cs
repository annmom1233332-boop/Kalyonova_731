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
        public Screening Screening { get; set; } = new();

        public SelectList HallOptions { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadHallsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadHallsAsync(Screening.HallId);
                return Page();
            }

            _context.Screenings.Add(Screening);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Сеанс успішно додано.";
            return RedirectToPage("./Index");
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