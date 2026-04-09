using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class DoctorScheduleRepositry : IDoctorScheduleRepositry
    {
        private readonly ApplicationDbContext _context;

        public DoctorScheduleRepositry(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateDoctorSchedule(DoctorSchedule Schedule)
        {
            await _context.AddAsync(Schedule);
            return await Save();
        }

        public async Task<bool> DeleteDoctorSchedule(DoctorSchedule Schedule)
        {
             _context.Remove(Schedule);
            return await Save();
        }

        public async Task<bool> DoctorScheduleExists(int ScheduleId)
        {
            return await _context.DoctorSchedules.AnyAsync(x => x.ID == ScheduleId);
        }

        public async Task<DoctorSchedule> GetDoctorSchedule(int ScheduleId)
        {
            return await _context.DoctorSchedules.Include(x=>x.Doctor).FirstOrDefaultAsync(x => x.ID == ScheduleId);
        }

        public async Task<ICollection<DoctorSchedule>> GetDoctorSchedules()
        {
            return await _context.DoctorSchedules.Include(x=>x.Doctor).Include(x=>x.User).ToListAsync();
        }
        public async Task<DoctorSchedule> GetDoctorScheduleByUserId(string userId)
        {
            return await _context.DoctorSchedules.Include(x => x.User).Include(x => x.Doctor).
                FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true : false;
        }

        public async Task<bool> UpdateDoctorSchedule(DoctorSchedule Schedule)
        {
            _context.Update(Schedule);
            return await Save();
        }
        public async Task<bool> HasScheduleConflict(int doctorId, DayOfWeek dayOfWeek, TimeSpan start, TimeSpan end,
        int? excludeScheduleId = null)
        {
            return await _context.DoctorSchedules.AnyAsync(s =>
            s.DoctorId == doctorId &&
            s.DayOfWeek == dayOfWeek &&
            (excludeScheduleId == null || s.ID != excludeScheduleId) &&
            start < s.EndTime &&
            end > s.StartTime
       );
        }

    }
}
