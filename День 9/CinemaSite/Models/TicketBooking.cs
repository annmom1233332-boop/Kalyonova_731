using System;
using System.ComponentModel.DataAnnotations;

namespace CinemaSite.Models
{
    public class TicketBooking
    {
        public int Id { get; set; }

        [Required]
        public int ScreeningId { get; set; }

        public Screening? Screening { get; set; }

        [Display(Name = "Кількість квитків")]
        [Range(1, 50, ErrorMessage = "Кількість квитків має бути від {1} до {2}.")]
        public int SeatsCount { get; set; }

        [Display(Name = "Контакт / Користувач")]
        [StringLength(120)]
        public string CustomerName { get; set; } = string.Empty;

        [Display(Name = "Дата бронювання")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsCancelled { get; set; }
    }
}