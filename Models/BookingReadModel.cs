namespace Facility_Management_D2.Models
{
    public class BookingReadModel
    {
        public int BookingId { get; set; }
        public int ResourceId { get; set; }

     
        public string Status { get; set; } = "Pending"; 

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public string? CreatedByUserId { get; set; }
        public string? Purpose { get; set; }
        public int? RequestedCapacity { get; set; }
    }
}
