using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CinemaSite.Models;

namespace CinemaSite.Pages.Screenings
{
    public class IndexModel : PageModel
    {
        public List<Screening> Screenings { get; set; } = new();

        public void OnGet()
        {
            Screenings = ScreeningStore.GetAll();
        }

        public IActionResult OnPostDelete(int id)
        {
            bool removed = ScreeningStore.Remove(id);

            TempData["Message"] = removed
                ? "Кіносеанс успішно видалено."
                : "Кіносеанс не знайдено.";

            return RedirectToPage();
        }
    }
}