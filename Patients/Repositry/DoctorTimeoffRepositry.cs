using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class DoctorTimeoffRepositry : IDoctorTimeoffRepositry
    {
        private readonly ApplicationDbContext _context;

        public DoctorTimeoffRepositry(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateDoctorTimeoff(DoctorTimeoff timeoff)
        {
            await _context.AddAsync(timeoff);
            return await Save();
        }

        public async Task<bool> DeleteDoctorTimeoff(DoctorTimeoff timeoff)
        {
            _context.Remove(timeoff);
            return await Save();
        }

        public async Task<bool> DoctorTimeoffExists(int TimeoffId)
        {
            return await _context.DoctorTimeoffs.AnyAsync(x => x.Id == TimeoffId);
        }

        public async Task<DoctorTimeoff?> GetDoctorTimeoff(int TimeoffId)
        {
            return await _context.DoctorTimeoffs.FirstOrDefaultAsync(x => x.Id == TimeoffId);
        }

        public async Task<ICollection<DoctorTimeoff>> GetDoctorTimeoffs()
        {
            return await _context.DoctorTimeoffs.Include(x=>x.Doctor).Include(x=>x.User).ToListAsync();
        }
        public async Task<DoctorTimeoff> GetDoctorTimeoffByUserId(string userId)
        {
            return await _context.DoctorTimeoffs.Include(x => x.Doctor).Include(x => x.User).
                FirstOrDefaultAsync(x => x.UserId == userId);

        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true : false; 
        }

        public async Task<bool> UpdateDoctorTimeoff(DoctorTimeoff timeoff)
        {
            _context.Update(timeoff);
            return await Save();
        }
        public async Task<bool> HasTimeoffConflict(int doctorId,DateTime start,DateTime end,
                                                   int? excludeId = null)
        {
            return await _context.DoctorTimeoffs.AnyAsync(t =>
                t.DoctorId == doctorId &&
                (excludeId == null || t.Id != excludeId) &&
                start < t.EndAT &&
                end > t.StartAte
        );
        }
    }
}
