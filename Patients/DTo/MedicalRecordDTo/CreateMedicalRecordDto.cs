using Patients.Models;

namespace Patients.DTo.MedicalRecordDTo
{
    public class CreateMedicalRecordDto
    {
        public int AppointmentId { get; set; }  
        public string Notes { get; set; }
    }
}
