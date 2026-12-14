
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaSite.Models
{
    public class Screening
    {
        public int Id { get; set; }

        [Display(Name = "Назва фільму")]
        [Required(ErrorMessage = "Вкажіть назву фільму")]
        [StringLength(200)]
        public string MovieTitle { get; set; } = string.Empty;

        [Display(Name = "Дата та час сеансу")]
        [Required(ErrorMessage = "Вкажіть дату та час початку")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime StartTime { get; set; }

        [Display(Name = "Ціна квитка")]
        [Range(50, 1000, ErrorMessage = "Ціна квитка має бути від 50 до 1000 грн")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2} грн")]
        public decimal TicketPrice { get; set; }

        [Display(Name = "Вільні місця")]
        [Range(0, 500, ErrorMessage = "Кількість вільних місць має бути від 0 до 500")]
        public int FreeSeats { get; set; }

        [Display(Name = "Кінозал")]
        [Required(ErrorMessage = "Оберіть зал")]
        public int HallId { get; set; }

        public Hall? Hall { get; set; }
    }
}

