using Patients.DTo;
using Patients.DTo.AppointmentDTo;
using Patients.Models;

namespace Patients.Interfaces
{
    public interface IAppointmentRepository
    {
        public Task<PagedResultDto<Appointment>> GetAppointments(AppointmentFilterDto query);
        public Task<ICollection<Appointment>> GetAppointmentDoctorByUserId(string userId);
        public Task<Appointment?> GetAppointmentById(int Id);
        public Task<ICollection<Appointment?>> GetAppointmentByUserId(string UserId);
        public Task<ICollection<Appointment>> GetAppointmentsByPatient(int PatientId);
        public Task<ICollection<Appointment>> GetAppointmentsByDoctor(int DoctorId);
        public Task<Appointment?> GetAppointmentWithDoctorService(int id);
        public Task<bool> AppointmentExists(int Id);
        public Task<bool> HasAppointmentConflict(int doctorId, DateTime start, DateTime end, int? excludeId = null);
        public Task<bool> CreateAppointment(Appointment appointment);
        public Task<bool> UpdateAppointment(Appointment appointment);
        public Task<bool> DeleteAppointment(Appointment appointment);
        public Task<bool> Save();

    }
}
