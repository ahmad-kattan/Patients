using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.DTo;
using Patients.DTo.AppointmentDTo;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AppointmentExists(int Id)
        {
            return await _context.Appointments.AnyAsync(x => x.Id == Id);
        }

        public async Task<bool> CreateAppointment(Appointment appointment)
        {
            await _context.AddAsync(appointment);
            return await Save();
        }

        public async Task<bool> DeleteAppointment(Appointment appointment)
        {
            _context.Remove(appointment);
            return await Save();
        }

        public async Task<Appointment?> GetAppointmentById(int Id)
        {
            return await _context.Appointments
                .Include(x=>x.Patient).Include(x=>x.DoctorService).
                ThenInclude(x=>x.Service).Include(x=>x.DoctorService).ThenInclude(x=>x.Doctor).FirstOrDefaultAsync(x => x.Id==Id);
        }

        public async Task<ICollection<Appointment>> GetAppointmentsByDoctor(int DoctorId)
        {
            return await _context.Appointments.Where(x => x.DoctorService.DoctorId == DoctorId)
                .Include(x => x.Patient).Include(x => x.DoctorService).
                ThenInclude(x => x.Service).Include(x => x.DoctorService).ThenInclude(x => x.Doctor)
                .ToListAsync();
        }

        public async Task<ICollection<Appointment>> GetAppointmentsByPatient(int PatientId)
        {
            return await _context.Appointments.Where(x => x.PatientId == PatientId).Include(x => x.Patient).Include(x => x.DoctorService).
                ThenInclude(x => x.Service).Include(x => x.DoctorService).ThenInclude(x => x.Doctor)
                .ToListAsync();

        }
        public async Task<ICollection<Appointment?>> GetAppointmentByUserId(string UserId)
        {
            return await _context.Appointments.
                Include(x => x.Patient)
               .Include(x => x.DoctorService).ThenInclude(x => x.Service)
               .Include(x => x.DoctorService).ThenInclude(x => x.Doctor).
               Include(x => x.User).
               Where(x => x.UserId == UserId).
               ToListAsync();
        }
        public async Task<ICollection<Appointment>> GetAppointmentDoctorByUserId(string userId)
        {
            return await _context.Appointments.
                   Include(x => x.Patient).
                   Include(x => x.DoctorService).ThenInclude(x => x.Service).
                   Include(x => x.DoctorService).ThenInclude(x => x.Doctor).
                   Include(x => x.User).
                   Where(x => x.DoctorService.Doctor.UserId == userId).
                   ToListAsync();
        }

        public async Task<PagedResultDto<Appointment>> GetAppointments(AppointmentFilterDto query)
        {
            var appointments = _context.Appointments.
                AsNoTracking().
                Include(x => x.Patient)
               .Include(x => x.DoctorService).ThenInclude(x => x.Service)
               .Include(x => x.DoctorService).ThenInclude(x => x.Doctor).
               Include(x=>x.User).
               AsQueryable();
            if (!string.IsNullOrWhiteSpace(query.patientName))
            {
                appointments=appointments.Where(x => x.Patient.Name.Contains(query.patientName));
            }
            if (query.Status.HasValue)
            {
                appointments=appointments.Where(x=>x.Status==query.Status);
            }
            if (!string.IsNullOrWhiteSpace(query.doctorName))
            {
                appointments = appointments.Where(x => x.DoctorService.Doctor.Name.
                Contains(query.doctorName));
            }
            if (query.FromDate.HasValue)
                appointments = appointments.Where(x => x.StartAt >= query.FromDate);
            if (query.ToDate.HasValue)
                appointments = appointments.Where(x => x.StartAt <= query.ToDate);

            var totaltcount = await appointments.CountAsync();
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Id", StringComparison.OrdinalIgnoreCase))
                {
                    appointments = query.IsDecsending ? appointments.OrderByDescending(x => x.Id) :
                        appointments.OrderBy(x => x.Id);
                }
                else if (query.SortBy.Equals("PatientId",StringComparison.OrdinalIgnoreCase))
                {
                    appointments = query.IsDecsending ? appointments.OrderByDescending(x => x.PatientId)
                        : appointments.OrderBy(x => x.PatientId);
                }
                else if (query.SortBy.Equals("Note", StringComparison.OrdinalIgnoreCase))
                {
                    appointments = query.IsDecsending ? appointments.OrderByDescending(x => x.Note)
                        : appointments.OrderBy(x => x.Note);
                }
                else if (query.SortBy.Equals("CreatedAt", StringComparison.OrdinalIgnoreCase))
                {
                    appointments = query.IsDecsending ? appointments.OrderByDescending(x => x.CreatedAt)
                        : appointments.OrderBy(x => x.CreatedAt);
                }
            }

            var SkipNumbers = (query.pageNumber - 1) * query.pageSize;
            var data = await appointments.Skip(SkipNumbers).Take(query.pageSize).ToListAsync();
            return new PagedResultDto<Appointment>
            {
                TotalCount = totaltcount,
                PageNumber = query.pageNumber,
                PageSize = query.pageSize,
                TotalPages = (int)Math.Ceiling(totaltcount / (double)query.pageSize),
                Items = data
            };
            //return await _context.Appointments.AsNoTracking().Include(x => x.Patient)
            //    .Include(x => x.DoctorService). ThenInclude(x => x.Service)
            //    .Include(x => x.DoctorService).ThenInclude(x => x.Doctor)
            //    .ToListAsync();
        }

        public async Task<bool> HasAppointmentConflict(int doctorId, DateTime start, DateTime end,
            int? excludeId = null)
        {
            return await _context.Appointments.AnyAsync(
                x => x.DoctorService.DoctorId == doctorId &&
                (excludeId == null || x.Id != excludeId) &&
                start < x.EndAt && 
                end > x.StartAt 
                );
        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true : false; 
        }

        public async Task<bool> UpdateAppointment(Appointment appointment)
        {
            appointment.UpdatedAt = DateTime.UtcNow;
            _context.Update(appointment);
            return await Save();
        }

        public async Task<Appointment?> GetAppointmentWithDoctorService(int id)
        {
            return await _context.Appointments.Include(x => x.DoctorService).ThenInclude(x=>x.Service)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
