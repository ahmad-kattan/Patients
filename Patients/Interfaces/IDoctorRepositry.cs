using Patients.DTo;
using Patients.DTo.DoctorDTo;
using Patients.Models;

namespace Patients.Interfaces
{
    public interface IDoctorRepositry
    {
        public Task<PagedResultDto<Doctor>> GetDoctors(DoctorFilterDto query);
        public Task<ICollection<DoctorSchedule>> GetDoctorSchedule(int doctorId);
        public Task<ICollection<DoctorTimeoff>> GetDoctorTimeOffs(int doctorId);
        public Task<Doctor> GetDoctorByUserId(string userId);
        public Task<Doctor> GetDoctor(int DoctorId);
        public Task<bool> DoctorExists(int DoctorId);
        public Task<bool> CreateDoctor(Doctor doctor);
        public Task<bool> DoctorNameExistsAsync(string name);
        public Task<bool> UpdateDoctor(Doctor doctor);
        public Task<bool> DeleteDoctor(Doctor doctor);
        public Task<bool> Save();
    }
}
