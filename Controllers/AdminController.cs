using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QueueManangementSystem.Constants;
using QueueManangementSystem.Data;

namespace QueueManangementSystem.Controllers
{
    //[Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("pending_count")]
        public IActionResult GetPendingCount()
        {
            var pendingCount = _db.Appointments.Count(a => a.Status == "Pending");

            return Ok(new { pendingCount });
        }

        [HttpGet("active_users_count")]
        public IActionResult GetActiveUsers()
        {
            var activeCount = _db.Users.Count(a => a.IsActive);
            return Ok(new { activeCount });
        }

        [HttpGet("GetAppointments")]
        public IActionResult GetAppointments()
        {
            var appointments = _db.Appointments
                .Include(a => a.User)
                .Include(a => a.AppointmentType)
                .Select(a => new
                {
                    a.Id,
                    UserName = a.User.Username,
                    AppointmentType = a.AppointmentType.Name,
                    a.Status,
                    a.Created
                });
            return Ok(appointments);
        }

        [HttpPut("appointments/{id}/approve")]
        public IActionResult Approve(int id)
        {
            var appointment = _db.Appointments.Find(id);

            if (appointment == null)
                return NotFound();

            appointment.Status = AppointmentStatus.Approved;
            appointment.Created = DateTime.UtcNow;

            _db.SaveChanges();
            return Ok(new { message = "Appointment approved successfully" });

        }

        [HttpPut("appointments/{id}/reject")]
        public IActionResult Reject(int id)
        {
            var appointment = _db.Appointments.Find(id);
            if (appointment == null)
                return NotFound();
            appointment.Status = AppointmentStatus.Rejected;
            appointment.Created = DateTime.UtcNow;

            _db.SaveChanges();

            return Ok(new { message = "Appointment rejected successfully" });
        }
    }
}
