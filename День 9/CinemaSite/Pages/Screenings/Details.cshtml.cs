using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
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

        public List<TicketBooking> ActiveBookings { get; set; } = new();

        [BindProperty]
        [Range(1, 50, ErrorMessage = "Вкажіть кількість квитків від {1} до {2}.")]
        public int SeatsToBook { get; set; } = 1;

        [BindProperty]
        [StringLength(120)]
        public string? CustomerName { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            return await LoadPageDataAsync(id);
        }

        public async Task<IActionResult> OnPostBookAsync(int id)
        {
            var screening = await _context.Screenings.FirstOrDefaultAsync(s => s.Id == id);
            if (screening == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await LoadPageDataAsync(id);
                return Page();
            }

            if (SeatsToBook <= 0)
            {
                ModelState.AddModelError(nameof(SeatsToBook), "Кількість квитків має бути більшою за 0.");
                await LoadPageDataAsync(id);
                return Page();
            }

            if (SeatsToBook > screening.FreeSeats)
            {
                ModelState.AddModelError(
                    nameof(SeatsToBook),
                    $"Недостатньо вільних місць. Доступно лише {screening.FreeSeats}."
                );
                await LoadPageDataAsync(id);
                return Page();
            }

            screening.FreeSeats -= SeatsToBook;

            var booking = new TicketBooking
            {
                ScreeningId = screening.Id,
                SeatsCount = SeatsToBook,
                CustomerName = string.IsNullOrWhiteSpace(CustomerName)
                    ? (User.Identity?.Name ?? "Гість")
                    : CustomerName.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsCancelled = false
            };

            _context.TicketBookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Заброньовано квитків: {SeatsToBook}. Залишилось вільних місць: {screening.FreeSeats}.";
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostCancelBookingAsync(int id, int bookingId)
        {
            var booking = await _context.TicketBookings
                .Include(b => b.Screening)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.ScreeningId == id);

            if (booking == null)
            {
                return NotFound();
            }

            if (!booking.IsCancelled && booking.Screening != null)
            {
                booking.IsCancelled = true;
                booking.Screening.FreeSeats += booking.SeatsCount;
                await _context.SaveChangesAsync();
                TempData["Message"] = $"Бронювання скасовано. Повернено вільних місць: {booking.SeatsCount}.";
            }

            return RedirectToPage(new { id });
        }

        private async Task<IActionResult> LoadPageDataAsync(int id)
        {
            var screening = await _context.Screenings
                .Include(s => s.Hall)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (screening == null)
            {
                return NotFound();
            }

            Screening = screening;
            ActiveBookings = await _context.TicketBookings
                .AsNoTracking()
                .Where(b => b.ScreeningId == id && !b.IsCancelled)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}