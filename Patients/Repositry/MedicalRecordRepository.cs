using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class MedicalRecordRepository : IMedicalRecordRepository
    {
        private readonly ApplicationDbContext _context;

        public MedicalRecordRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateMedicalRecord(MedicalRecord record)
        {
            await _context.AddAsync(record);
            return await Save();
        }

        public async Task<bool> DeleteMedicalRecord(MedicalRecord record)
        {
            _context.Remove(record);
            return await Save();
        }

        public async Task<ICollection<MedicalRecord>> GetAll()
        {
            return await _context.MedicalRecords.Include(x => x.Appointment).ThenInclude(x => x.Patient)
                .Include(x => x.Appointment).ThenInclude(x => x.DoctorService).ThenInclude(x => x.Doctor)
                .ToListAsync();
        }

        public async Task<MedicalRecord> GetByAppointmentId(int appointmentId)
        {
            return await _context.MedicalRecords.Include(x => x.Appointment).ThenInclude(x => x.Patient)
                .Include(x => x.Appointment).ThenInclude(x => x.DoctorService).ThenInclude(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.AppointmentId == appointmentId);
        }

        public async Task<MedicalRecord> GetById(int id)
        {
            return await _context.MedicalRecords
               .Include(x => x.Appointment)
               .ThenInclude(a => a.Patient)
               .Include(x => x.Appointment)
               .ThenInclude(a => a.DoctorService)
               .ThenInclude(ds => ds.Doctor)
               .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> MedicalRecordExists(int Id)
        {
            return await _context.MedicalRecords.AnyAsync(x => x.Id == Id);
        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true :false;
        }

        public async Task<bool> UpdateMedicalRecord(MedicalRecord record)
        {
            _context.Update(record);
            return await Save();
        }
    }
}
