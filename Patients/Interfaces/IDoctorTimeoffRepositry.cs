using Patients.Models;

namespace Patients.Interfaces
{
    public interface IDoctorTimeoffRepositry
    {
        public Task<ICollection<DoctorTimeoff>> GetDoctorTimeoffs();
        public Task<DoctorTimeoff> GetDoctorTimeoffByUserId(string userId);
        public Task<DoctorTimeoff?> GetDoctorTimeoff(int TimeoffId);
        public Task<bool> DoctorTimeoffExists(int TimeoffId);
        public Task<bool> CreateDoctorTimeoff(DoctorTimeoff timeoff);
        public Task<bool> UpdateDoctorTimeoff(DoctorTimeoff timeoff);
        public Task<bool> DeleteDoctorTimeoff(DoctorTimeoff timeoff);
        public Task<bool> HasTimeoffConflict(int doctorId, DateTime start, DateTime end,int? excludeId = null);
        public Task<bool> Save();
    }
}
