using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CinemaSite.Pages.Halls
{
    public class HallWithCountViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Seats { get; set; }
        public bool Is3D { get; set; }
        public int ScreeningsCount { get; set; }
    }

    public class IndexModel : PageModel
    {
        private readonly CinemaDbContext _context;

        public IndexModel(CinemaDbContext context)
        {
            _context = context;
        }

        public List<HallWithCountViewModel> Halls { get; set; } = new();

        public async Task OnGetAsync()
        {
            Halls = await _context.Halls
                .OrderBy(h => h.Name)
                .Select(h => new HallWithCountViewModel
                {
                    Id = h.Id,
                    Name = h.Name,
                    Seats = h.Seats,
                    Is3D = h.Is3D,
                    ScreeningsCount = h.Screenings.Count
                })
                .ToListAsync();
        }
    }
}