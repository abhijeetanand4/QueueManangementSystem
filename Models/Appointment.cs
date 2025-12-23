namespace QueueManangementSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public int AppointmentTypeId { get; set; }
        public string Status { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public User User { get; set; }
        public AppointmentType AppointmentType { get; set; }
    }
}
