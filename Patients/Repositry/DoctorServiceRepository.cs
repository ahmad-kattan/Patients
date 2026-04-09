using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class DoctorServiceRepository : IDoctorServiceRepository
    {
        private readonly ApplicationDbContext _context;

        public DoctorServiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<DoctorService>> GetServicesByDoctor(int doctorId)
        {
            return await _context.DoctorServices.Where(x => x.DoctorId == doctorId)
                .Include(x => x.Service).Include(x=>x.Doctor).ToListAsync();
        }

        public async Task<bool> CreateDoctorService(DoctorService doctorService)
        {
            await _context.AddAsync(doctorService);
            return await Save();
        }

        public async Task<bool> DeleteDoctorService(DoctorService doctorService)
        {
            _context.Remove(doctorService);
            return await Save();
        }

        public async Task<bool> DoctorServiceExists(int doctorId, int serviceId)
        {
            return await _context.DoctorServices.AnyAsync
                (x => x.ServiceId == serviceId && x.DoctorId == doctorId);
        }
        public async Task<bool> DoctorServiceExists(int doctorserviceId)
        {
            return await _context.DoctorServices.AnyAsync
                (x => x.Id==doctorserviceId);
        }
        public async Task<DoctorService> GetDoctorServiceByID(int id)
        {
            return await _context.DoctorServices.Include(x => x.Service).Include(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ICollection<DoctorService>> GetDoctorServices()
        {
            return await _context.DoctorServices.Include(x=>x.Service).Include(x=>x.Doctor).ToListAsync();
        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true : false;
        }

        public async Task<ICollection<DoctorService>> GetDoctorsByService(int serviceId)
        {
            return await _context.DoctorServices.Where(x => x.ServiceId == serviceId).
                Include(x => x.Doctor).Include(x=>x.Service).ToListAsync();
        }
    }
}
