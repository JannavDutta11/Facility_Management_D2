namespace Facility_Management_D2.Models
{
    public class NoShowLog
    {
        public int NoShowLogId { get; set; }
        public int BookingId { get; set; }
        public DateTime MarkedAt { get; set; } = DateTime.UtcNow;
        public string Reason { get; set; } = "No check-in within grace period";
        public string? MarkedBy { get; set; }
    }
}
