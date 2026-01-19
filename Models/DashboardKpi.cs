namespace Facility_Management_D2.Models
{
    public class DashboardKpi
    {
        public int TotalResources { get; set; }
        public int ActiveBookings { get; set; }
        public double NoShowRate { get; set; }
        public double MaintenanceDowntimePercentage { get; set; }
    }


    public class PeakUsage
    {
        public string ?TimeSlot { get; set; }
        public int BookingCount { get; set; }

    }


    public class Utilization
    {
        public string ?ResourceName { get; set; }
        public double UtilizationPercentage { get; set; }
    }

}

