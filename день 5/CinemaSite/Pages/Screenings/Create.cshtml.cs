
using System;
using System.Linq;
using CinemaSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CinemaSite.Pages.Screenings
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Screening Screening { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Перевірка дати сеансу
            if (Screening.StartTime < DateTime.Now)
            {
                ModelState.AddModelError(
                    "Screening.StartTime",
                    "Дата та час сеансу не можуть бути в минулому."
                );
            }

            // Перевірка на дублювання сеансу в одному кінозалі
            bool duplicate = ScreeningStore.GetAll().Any(s =>
                s.HallName.Equals(
                    Screening.HallName,
                    StringComparison.OrdinalIgnoreCase
                )
                && s.StartTime == Screening.StartTime
            );

            if (duplicate)
            {
                ModelState.AddModelError(
                    "Screening.StartTime",
                    "У цьому кінозалі вже заплановано сеанс на цей час."
                );
            }

            // Перевірка всіх правил моделі
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Додавання нового кінопоказу
            ScreeningStore.Add(Screening);

            TempData["Message"] = "Кінопоказ успішно додано.";

            return RedirectToPage("Index");
        }
    }
}

