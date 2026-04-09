using Patients.Models;


namespace Patients.DTo.AppointmentDTo
{
    public class CreateAppointmentDto
    {
        public int PatientId { get; set; }
        public int DoctorServiceId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string? Note { get; set; }
    }
}
