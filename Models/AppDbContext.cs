using Facility_Management_D2.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.AccessControl;

namespace Facility_Management_D1.Models

{

    public class AppDbContext : DbContext

    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)

        {

        }

        public DbSet<Resource> Resource{ get; set; }

        public DbSet<Categories> Categories { get; set; }

        public DbSet<Facility_Management_D2.Models.ResourceType> ResourceTypes { get; set; }


        public DbSet<Booking>   Booking{ get; set; }

        public DbSet<BookingDto> BookingDto { get; set; }

        public DbSet<BookingStatus> BookingStatus { get; set; }

        public DbSet<DashboardKpi> DashboardKpi { get; set; }



    }

}

