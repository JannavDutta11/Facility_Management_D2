namespace Facility_Management_D2.Models
{
    public enum UsageStatus
    {
        NotStarted = 0,
        CheckedIn = 1,
        Completed = 2,
        NoShow = 3
    }
    public class UsageLog
    {
        public int UsageLogId { get; set; }

        public int BookingId { get; set; }

        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualEndTime { get; set; }
        public int? ActualCapacityUsed { get; set; }

        public UsageStatus Status { get; set; } = UsageStatus.NotStarted;

        public string? LastUpdatedBy { get; set; }
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
        public string? AdminRemarks { get; set; }


    }
}
