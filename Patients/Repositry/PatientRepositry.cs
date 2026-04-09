using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.DTo.PatientDTO;
using Patients.DTo;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class PatientRepositry : IPatientRepositry
    {
        private readonly ApplicationDbContext _context;

        public PatientRepositry(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> PatientNameExistsAsync(string name)
        {
            return await _context.patients
                .AnyAsync(p => p.Name.ToUpper() == name.ToUpper());
        }
        public async Task<bool> CreatePatient(Patient patient)
        {
            await _context.patients.AddAsync(patient);
            return await Save();
        }

        public async Task<ICollection<Appointment>> GetAppointmentPatient(int patientId)
        {
            return await _context.Appointments.AsNoTracking().Where(x => x.PatientId == patientId).ToListAsync();
        }

        public async Task<Patient?> GetPatient(int Id)
        {
            return await _context.patients.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==Id);
        }
        public async Task<Patient> GetpatienByUserId(string userId)
        {
            return await _context.patients.Include(x=>x.User)
                .FirstOrDefaultAsync(x => x.UserId == userId);
                
        }


        public async Task<PagedResultDto<Patient>> GetPatients(PatientFilterDto query)
        {
            var patient= _context.patients.AsNoTracking().Include(x=>x.User).Include(x=>x.Appointments).AsQueryable();
            if (query.patientId.HasValue)
                patient = patient.Where(x => x.Id == query.patientId);
            if (!string.IsNullOrWhiteSpace(query.PatientName))
                patient = patient.Where(x => EF.Functions.Like(x.Name, $"%{query.PatientName}"));
            if (query.FromDate.HasValue)
                patient = patient.Where(x => x.CreatedAt >= query.FromDate);
            if (query.ToDate.HasValue)
                patient = patient.Where(x => x.CreatedAt <= query.ToDate);
            var totalCount = await patient.CountAsync();
            switch (query.SortBy?.ToLowerInvariant())
            {
                case "name":
                    patient = query.IsDecsending ? patient.OrderByDescending(x => x.Name) :
                        patient.OrderBy(x => x.Name);
                    break;
                case "id":
                    patient = query.IsDecsending ? patient.OrderByDescending(x => x.Id) :
                        patient.OrderBy(x => x.Id);
                    break;
                default:
                    patient = query.IsDecsending ? patient.OrderByDescending(x => x.CreatedAt) :
                        patient.OrderBy(x => x.CreatedAt);
                    break;
            }
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            var data = await patient.Skip(skipNumber).Take(query.PageSize).ToListAsync();
            return new PagedResultDto<Patient>
            {
                PageSize = query.PageSize,
                PageNumber = query.PageNumber,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
                Items = data
            };
        }

        public async Task<bool> PatientExists(int Id)
        {
            return await _context.patients.AsNoTracking().AnyAsync(x=>x.Id==Id);
        }

        public async Task<bool> Save()
        {
            var saved =  await _context.SaveChangesAsync();
            return saved > 0 ? true : false;
        }

        public async Task<bool> UpdatePatient(Patient patient)
        {
            _context.Update(patient);
            return await Save();
        }

        public async Task<bool> DeletePatient(Patient patient)
        {
           _context.patients.Remove(patient);
            return await Save();
        }
        public async Task<int> GetPatientCount()
        {
            return await _context.patients.CountAsync();
        }
    }
}
