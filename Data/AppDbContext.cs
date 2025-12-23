using Microsoft.EntityFrameworkCore;
using QueueManangementSystem.Models;

namespace QueueManangementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentType> AppointmentsTypes { get; set; }
    }
}
