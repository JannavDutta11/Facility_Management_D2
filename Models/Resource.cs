namespace Facility_Management_D2.Models
{
    public class Resource
    {
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }

        public string Location { get; set; }

        public int Capacity { get; set; }

        public ResourceType ResourceType { get; set; }
        public Categories Category { get; set; }

        public bool IsMonday { get; set; }
        public bool IsTuesday { get; set; }
        public bool IsWednesday { get; set; }
        public bool IsThursday { get; set; }
        public bool IsFriday { get; set; }
        public bool IsSaturday { get; set; }
        public bool IsSunday { get; set; }

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public int MaxBookingDurationInHours { get; set; }
        public int BufferTimeInMinutes { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
