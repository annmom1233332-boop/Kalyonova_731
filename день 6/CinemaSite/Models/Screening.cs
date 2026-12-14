using System;
using System.ComponentModel.DataAnnotations;

namespace CinemaSite.Models
{
    public class Screening
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть назву фільму")]
        [StringLength(200)]
        public string MovieTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть дату та час початку")]
        public DateTime StartTime { get; set; }

        [Range(1, 10000, ErrorMessage = "Ціна квитка має бути додатньою")]
        public decimal TicketPrice { get; set; }

        [Range(0, 1000, ErrorMessage = "Кількість вільних місць не може бути від'ємною")]
        public int FreeSeats { get; set; }

        [Required(ErrorMessage = "Оберіть зал")]
        public int HallId { get; set; }

        public Hall? Hall { get; set; }
    }
}