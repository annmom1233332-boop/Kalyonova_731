using System.Threading.Tasks;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings
{
    public class DeleteModel : PageModel
    {
        private readonly CinemaDbContext _context;

        public DeleteModel(CinemaDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Screening? Screening { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Screening = await _context.Screenings
                .Include(s => s.Hall)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (Screening == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var screening = await _context.Screenings.FindAsync(id);
            if (screening == null)
            {
                return NotFound();
            }

            try
            {
                _context.Screenings.Remove(screening);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Кінопоказ успішно видалено.";
            }
            catch (DbUpdateException)
            {
                TempData["Message"] = "Не вдалося видалити кінопоказ через пов'язані записи.";
            }

            return RedirectToPage("./Index");
        }
    }
}