
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CinemaSite.Models;

namespace CinemaSite.Pages.Screenings
{
    public class DetailsModel : PageModel
    {
        public Screening Screening { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            Screening? screening = ScreeningStore.Find(id);

            if (screening == null)
            {
                return NotFound();
            }

            Screening = screening;

            return Page();
        }
    }
}
