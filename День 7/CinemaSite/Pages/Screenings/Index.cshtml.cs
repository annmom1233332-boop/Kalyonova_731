
using System.Linq;
using System.Threading.Tasks;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Screenings
{
    public class IndexModel : PageModel
    {
        private readonly CinemaDbContext _context;

        public IndexModel(CinemaDbContext context)
        {
            _context = context;
        }

        public IList<Screening> Screenings { get; set; } = new List<Screening>();

        public async Task OnGetAsync()
        {
            Screenings = await _context.Screenings
                .Include(s => s.Hall)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }
    }
}
