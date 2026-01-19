using Microsoft.EntityFrameworkCore;

namespace Facility_Management_D2.Models

{

    public class AppDbContext : DbContext

    {

        public AppDbContext(DbContextOptions<AppDbContext> options)

            : base(options)

        {

        }

        // Dev 1 - Resource Master

        public DbSet<Resource> Resources { get; set; }

        // Dev 2 - Booking

        public DbSet<Booking> Bookings { get; set; }

        // Dev 4 - Maintenance (YOUR PART)

        public DbSet<Maintenance> Maintenances { get; set; }

        // Dev 3 / Dev 5 (Already in repo)

        public DbSet<UsageLog> UsageLogs { get; set; }

        public DbSet<NoShowLog> NoShowLogs { get; set; }

        public DbSet<DashboardKpi> DashboardKpis { get; set; }

        public DbSet<ResourceType> ResourceTypes { get; set; }

        public DbSet<Categories> Categories { get; set; }

    }

}
