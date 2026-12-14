namespace CinemaSite.Models
{
    public class Screening
    {
        public int Id { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string HallName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public decimal TicketPrice { get; set; }
        public int FreeSeats { get; set; }
    }
}
