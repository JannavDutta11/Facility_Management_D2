using Facility_Management_D2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Facility_Management_D2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MaintenanceController(AppDbContext context)
        {
            _context = context;
        }
        // 1️⃣ Add maintenance
        [HttpPost]
        public async Task<IActionResult> AddMaintenance(Maintenance maintenance)
        {
            _context.Maintenances.Add(maintenance);
            await _context.SaveChangesAsync();
            return Ok(maintenance);
        }
        // 2️⃣ Get maintenance by resource
        [HttpGet("resource/{resourceId}")]
        public async Task<IActionResult> GetMaintenanceByResource(int resourceId)
        {
            var data = await _context.Maintenances
                .Where(m => m.ResourceId == resourceId)
                .ToListAsync();
            return Ok(data);
        }
        // 3️⃣ Check if resource is under maintenance
        [HttpGet("active/{resourceId}")]
        public async Task<IActionResult> IsUnderMaintenance(int resourceId)
        {
            var now = DateTime.Now;
            var exists = await _context.Maintenances.AnyAsync(m =>
                m.ResourceId == resourceId &&
                m.StartDateTime <= now &&
                m.EndDateTime >= now &&
                !m.IsCompleted);
            return Ok(exists);
        }
        // 4️⃣ Complete maintenance
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteMaintenance(int id)
        {
            var maintenance = await _context.Maintenances.FindAsync(id);
            if (maintenance == null)
                return NotFound();
            maintenance.IsCompleted = true;
            await _context.SaveChangesAsync();
            return Ok("Maintenance completed");
        }
    }
}