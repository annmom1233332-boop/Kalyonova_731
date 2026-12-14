using System.Threading.Tasks;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings
{
    public class DetailsModel : PageModel
    {
        private readonly CinemaDbContext _context;

        public DetailsModel(CinemaDbContext context)
        {
            _context = context;
        }

        public Screening Screening { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var screening = await _context.Screenings
                .Include(s => s.Hall)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (screening == null)
            {
                return NotFound();
            }

            Screening = screening;
            return Page();
        }
    }
}
