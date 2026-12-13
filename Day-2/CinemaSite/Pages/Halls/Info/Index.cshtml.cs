using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Halls.Info
{
    public class IndexModel : PageModel
    {
        public string? Hall { get; set; }

        public void OnGet(string? hall)
        {
            Hall = hall;
        }
    }
}

