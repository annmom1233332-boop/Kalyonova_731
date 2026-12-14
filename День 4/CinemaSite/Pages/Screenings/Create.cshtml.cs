using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CinemaSite.Models;

namespace CinemaSite.Pages.Screenings
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Screening Screening { get; set; } = new Screening();

        public void OnGet()
        {
            Screening.StartTime = DateTime.Today.AddDays(1).AddHours(18);
            Screening.TicketPrice = 150m;
        }

        public IActionResult OnPost()
        {
            if (Screening.FreeSeats < 0)
            {
                ModelState.AddModelError(
                    "Screening.FreeSeats",
                    "Кількість вільних місць не може бути від’ємною."
                );
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            ScreeningStore.Add(Screening);

            TempData["Message"] =
                $"Кіносеанс «{Screening.MovieTitle}» успішно додано.";

            return RedirectToPage("Index");
        }
    }
}
