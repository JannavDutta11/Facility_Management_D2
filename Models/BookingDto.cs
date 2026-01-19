namespace Facility_Management_D2.Models
{
    public class BookingDto
    {
        public int ResourceId  { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string ?Purpose { get; set; }

        public int NumberOfUsers { get; set; }

    }
}
