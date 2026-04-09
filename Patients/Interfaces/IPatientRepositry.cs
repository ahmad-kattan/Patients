using Patients.DTo;
using Patients.DTo.PatientDTO;
using Patients.Models;

namespace Patients.Interfaces
{
    public interface IPatientRepositry
    {
        public Task<PagedResultDto<Patient>> GetPatients(PatientFilterDto query);
        public Task<Patient> GetpatienByUserId(string userId);
        public Task<Patient?> GetPatient(int Id);
        public Task<ICollection<Appointment>> GetAppointmentPatient(int patientId);
        public Task<bool> PatientExists(int Id);
        public Task<bool> CreatePatient(Patient patient);
        public Task<bool> PatientNameExistsAsync(string name);
        public Task<bool> UpdatePatient(Patient patient);
        public Task<bool> DeletePatient(Patient patient);
        public Task<bool> Save();
        
    }
}
