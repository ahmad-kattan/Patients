using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.DTo.DoctorDTo;
using Patients.DTo;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class DoctorRepositry : IDoctorRepositry
    {
        private readonly ApplicationDbContext _context;

        public DoctorRepositry(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateDoctor(Doctor doctor)
        {
            await _context.AddAsync(doctor);
            return await Save();
        }

        public async Task<bool> DeleteDoctor(Doctor doctor)
        {
            _context.Remove(doctor);
            return await Save();
        }

        public Task<bool> DoctorExists(int DoctorId)
        {
            return _context.Doctors.AnyAsync(x => x.Id == DoctorId);
        }

        public async Task<bool> DoctorNameExistsAsync(string name)
        {
            return await _context.Doctors.AnyAsync(x => x.Name.TrimEnd().ToUpper() == name.TrimEnd().ToUpper());
        }

        public async Task<Doctor?> GetDoctor(int DoctorId)
        {
            return await _context.Doctors.Include(x=>x.User).FirstOrDefaultAsync(x => x.Id == DoctorId);
        }
        public async Task<Doctor> GetDoctorByUserId(string userId)
        {
            return await _context.Doctors.Include(x => x.User).FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<PagedResultDto<Doctor>> GetDoctors(DoctorFilterDto query)
        {
            var docotr = _context.Doctors.AsNoTracking().Include(x=>x.User).AsQueryable();
            if (query.doctorId.HasValue)
                docotr = docotr.Where(x => x.Id == query.doctorId);
            if (!string.IsNullOrWhiteSpace(query.doctorName))
                docotr=docotr.Where(x=>EF.Functions.Like(x.Name,$"%{query.doctorName}%"));
            if (!string.IsNullOrWhiteSpace(query.Specialization))
                docotr = docotr.Where(x => x.Specialization == query.Specialization);
            if (query.FromDate.HasValue)
                docotr=docotr.Where(x=>x.CreatedAt >= query.FromDate);
            if (query.ToDate.HasValue)
                docotr = docotr.Where(x => x.CreatedAt <= query.ToDate);
            var totalCount = await docotr.CountAsync();
            switch(query.SortBy?.ToLowerInvariant())
            {
                case "name":
                    docotr = query.IsDecsending ? docotr.OrderByDescending(x => x.Name) :
                        docotr.OrderBy(x=>x.Name);
                    break;
                case "specialization":
                    docotr = query.IsDecsending ? docotr.OrderByDescending(x => x.Specialization):
                        docotr.OrderBy(x => x.Specialization);
                    break;
                default:
                    docotr=query.IsDecsending ? docotr.OrderByDescending(x => x.CreatedAt):
                        docotr.OrderBy(x=>x.CreatedAt);
                    break;
            }
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            var data = await docotr.Skip(skipNumber).Take(query.PageSize).ToListAsync();
            return new PagedResultDto<Doctor>
            {
                PageSize = query.PageSize,
                PageNumber = query.PageNumber,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
                Items = data
            };
        }

        public async Task<ICollection<DoctorSchedule>> GetDoctorSchedule(int doctorId)
        {
            return await _context.DoctorSchedules.Where(x => x.DoctorId == doctorId).ToListAsync();
        }

        public async Task<ICollection<DoctorTimeoff>> GetDoctorTimeOffs(int doctorId)
        {
            return await _context.DoctorTimeoffs.Where(x => x.DoctorId == doctorId).ToListAsync();

        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true : false;
        }

        public async Task<bool> UpdateDoctor(Doctor doctor)
        {
            _context.Update(doctor);
            return await Save();
        }
    }
}
