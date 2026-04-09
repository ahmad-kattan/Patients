using Patients.Models;

namespace Patients.Interfaces
{
    public interface IDoctorScheduleRepositry
    {
        public Task<ICollection<DoctorSchedule>> GetDoctorSchedules();
        public Task<DoctorSchedule> GetDoctorSchedule(int ScheduleId);
        public Task<DoctorSchedule> GetDoctorScheduleByUserId(string userId);
        public Task<bool> DoctorScheduleExists(int ScheduleId);
        public Task<bool> CreateDoctorSchedule(DoctorSchedule Schedule);
        public Task<bool> UpdateDoctorSchedule(DoctorSchedule Schedule);
        public Task<bool> DeleteDoctorSchedule(DoctorSchedule Schedule);
        public Task<bool> HasScheduleConflict(int doctorId,DayOfWeek dayOfWeek,TimeSpan start,TimeSpan end,
        int? excludeScheduleId = null);
        public Task<bool> Save();
    }
}
