
using System;
using System.ComponentModel.DataAnnotations;

namespace CinemaSite.Models
{
    public class Screening
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть назву фільму")]
        [StringLength(200, MinimumLength = 2,
            ErrorMessage = "Назва фільму має містити від 2 до 200 символів")]
        public string MovieTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть кінозал")]
        public string HallName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть дату та час сеансу")]
        public DateTime StartTime { get; set; }

        [Range(50, 1000,
            ErrorMessage = "Ціна квитка має бути від 50 до 1000 грн")]
        public decimal TicketPrice { get; set; }

        [Range(0, 500,
            ErrorMessage = "Кількість вільних місць має бути від 0 до 500")]
        public int FreeSeats { get; set; }
    }
}
