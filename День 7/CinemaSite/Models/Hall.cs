using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CinemaSite.Models
{
    public class Hall
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть назву залу")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 1000, ErrorMessage = "Кількість місць має бути від 1 до 1000")]
        public int Seats { get; set; }

        public bool Is3D { get; set; }

        public List<Screening> Screenings { get; set; } = new();
    }
}