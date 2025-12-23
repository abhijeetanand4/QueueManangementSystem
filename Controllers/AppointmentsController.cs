using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueManangementSystem.Data;
using QueueManangementSystem.DTOs;
using System.Security.Claims;
using QueueManangementSystem.Models;
using QueueManangementSystem.Constants;
using Microsoft.EntityFrameworkCore;

namespace QueueManangementSystem.Controllers
{
    //[Authorize(Roles ="User")]
    [ApiController]
    [Route("api/appointments")]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IRabbitMqService _rabbitMqService;
        public AppointmentsController(AppDbContext db, IRabbitMqService rabbitMqService)
        {
            _db = db;
            _rabbitMqService = rabbitMqService;
        }

        [HttpGet("types")]
        public IActionResult GetAppointmentTypes()
        {   var types = _db.AppointmentsTypes
                .Select(t => new
                {
                    t.Id,
                    t.Name,
                });
            return Ok(types);
        }

        [HttpGet("my")]
        public IActionResult MyAppointments()
        {
            var userIdClaim = User.FindFirst("id");
            if (userIdClaim == null)
            {
                return Unauthorized(new { message = "User ID not found in token" });
            }

            var userId = int.Parse(userIdClaim.Value);

            var data = _db.Appointments
                .Include(a => a.AppointmentType)
                .Where(a => a.UserId == userId)
                .Select(a => new
                {
                    a.Id,
                    AppointmentType = a.AppointmentType.Name,
                    a.Status
                    
                });

            return Ok(data);
        }

        [HttpPost]
        public IActionResult CreateAppointments(CreateAppointmentDto dto)
        {
            var userIdClaim = User.FindFirst("id");
            if (userIdClaim == null)
            {
                return Unauthorized(new { message = "User ID not found in token" });
            }

            var userId = int.Parse(userIdClaim.Value);

            var appointment = new Appointment
            {
                UserId = userId,
                AppointmentTypeId = dto.AppointmentTypeId,
                Status = AppointmentStatus.Pending,
                Created = DateTime.UtcNow
            };
            _db.Appointments.Add(appointment);
            _db.SaveChanges();

            _rabbitMqService.PublishAppointmentCreated(appointment.Id);

            return Ok(new { appointment.Id });
        }

        [HttpPost("{id}/confirm")]
        public IActionResult ConfirmAppointment(int id)
        {
            var userIdClaim = User.FindFirst("id");
            if (userIdClaim == null)
            {
                return Unauthorized(new { message = "User ID not found in token" });
            }

            var userId = int.Parse(userIdClaim.Value);

            var appointment = _db.Appointments
                .FirstOrDefault(a => a.Id == id && a.UserId == userId);

            if (appointment == null)
                return NotFound();

            if (appointment.Status != AppointmentStatus.Approved)
                return BadRequest(new { message = "Only approved appointments can be confirmed" });

            appointment.Status = AppointmentStatus.Confirmed;
            

            _db.SaveChanges();

            return Ok(new { message = "Appointment confirmed" });
        }

        [HttpPost("{id}/cancel")]
        public IActionResult CancelAppointments(int id)
        {
            var userIdClaim = User.FindFirst("id");
            if (userIdClaim == null)
            {
                return Unauthorized(new { message = "User ID not found in token" });
            }

            var userId = int.Parse(userIdClaim.Value);

            var appointment = _db.Appointments
                .FirstOrDefault(a => a.Id == id && a.UserId == userId);

            if (appointment == null)
                return NotFound();

            if(appointment.Status != AppointmentStatus.Rejected)
                appointment.Status = AppointmentStatus.Cancelled;

            return Ok(new { message = "Appointment cancelled successfully" });
        }
    }
}
