using Patients.Models;

namespace Patients.DTo.MedicalRecordDTo
{
    public class MedicalRecordDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
