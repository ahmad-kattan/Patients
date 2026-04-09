using Patients.Models;

namespace Patients.Interfaces
{
    public interface IMedicalRecordRepository
    {
        public Task<ICollection<MedicalRecord>> GetAll();
        public Task<MedicalRecord> GetById(int id);
        public Task<MedicalRecord> GetByAppointmentId(int appointmentId);
        public Task<bool> MedicalRecordExists(int Id);
        Task<bool> CreateMedicalRecord(MedicalRecord record);
        Task<bool> UpdateMedicalRecord(MedicalRecord record);
        Task<bool> DeleteMedicalRecord(MedicalRecord record);
        Task<bool> Save();

    }
}
