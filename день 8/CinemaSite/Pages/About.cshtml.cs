using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages
{
    public class AboutModel : PageModel
    {
        public string CurrentDateTime { get; set; } = string.Empty;

        public void OnGet()
        {
            CurrentDateTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }
    }
}

