using Patients.Models;

namespace Patients.Interfaces
{
    public interface IDoctorServiceRepository
    {
        public Task<ICollection<DoctorService>> GetDoctorServices();
        public Task<DoctorService> GetDoctorServiceByID(int id);
        public Task<ICollection<DoctorService>> GetServicesByDoctor(int doctorId);
        public Task<ICollection<DoctorService>> GetDoctorsByService(int serviceId);
        public Task<bool> DoctorServiceExists(int doctorserviceId);
        public Task<bool> DoctorServiceExists(int doctorId,int serviceId);
        public Task<bool> CreateDoctorService(DoctorService doctorService);
        public Task<bool> DeleteDoctorService(DoctorService doctorService);
        Task<bool> Save();

    }
}
