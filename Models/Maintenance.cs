namespace Facility_Management_D2.Models
{
    public class Maintenance
    {
        public int MaintenanceId { get; set; }
        public int ResourceId { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string ?Reason { get; set; }
        public string ?Status { get; set; }

    }
}
