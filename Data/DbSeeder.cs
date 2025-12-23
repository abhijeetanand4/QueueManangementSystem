using Microsoft.EntityFrameworkCore;
using QueueManangementSystem.Data;
using QueueManangementSystem.Models;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        SeedUsers(db);
        SeedAppointmentTypes(db);
    }

    private static void SeedUsers(AppDbContext db)
    {
        if (!db.Users.Any(u => u.Role == "Admin"))
        {
            var admin = new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.Users.Add(admin);
            db.SaveChanges();
        }
    }

    private static void SeedAppointmentTypes(AppDbContext db)
    {
        if (!db.AppointmentsTypes.Any())
        {
            db.AppointmentsTypes.AddRange(
                new AppointmentType { Name = "General Consultation" },
                new AppointmentType { Name = "Technical Support" },
                new AppointmentType { Name = "VIP Meeting" }
            );

            db.SaveChanges();
        }
    }
}
