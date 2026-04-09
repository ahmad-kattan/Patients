using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.DTo.ServiceDTO;
using Patients.DTo;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class ServiceRepositry : IServiceRepositry
    {
        private readonly ApplicationDbContext _context;

        public ServiceRepositry(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateService(Service service)
        {
            await _context.Services.AddAsync(service);
            return await Save();
        }

        public async Task<bool> DeleteService(Service service)
        {
            _context.Remove(service);
            return await Save();
        }

        public async Task<Service> GetService(int servicId)
        {
            return await _context.Services.Include(x=>x.User).FirstOrDefaultAsync(x => x.Id == servicId);
        }

        public async Task<PagedResultDto<Service>> GetServices(ServiceFilterDto query)
        {
            var service= _context.Services.AsNoTracking().Include(x=>x.User).AsQueryable();
            if (query.serviceId.HasValue)
                service = service.Where(x => x.Id == query.serviceId);
            if (!string.IsNullOrWhiteSpace(query.ServiceName))
                service = service.Where(x => EF.Functions.Like(x.Name, $"%{query.ServiceName}%"));
            if (query.MinPrice.HasValue)
                service = service.Where(x => x.EstimatedPrice >= query.MinPrice);
            if (query.MaxPrice.HasValue)
                service = service.Where(x => x.EstimatedPrice <= query.MaxPrice);
            if (query.EstimatedDuration.HasValue)
                service = service.Where(x => x.EstimatedDuration == query.EstimatedDuration);
            if (query.FromDate.HasValue)
                service = service.Where(x => x.CreatedAt >= query.FromDate);
            if (query.ToDate.HasValue)
                service = service.Where(x => x.CreatedAt <= query.ToDate);
            var totalCount = await service.CountAsync();
            switch (query.SortBy?.Replace("_","").Replace("-","").ToLowerInvariant())
            {
                case "name":
                    service = query.IsDecsending ? service.OrderByDescending(x => x.Name) :
                        service.OrderBy(x => x.Name);
                    break;
                case "estimatedprice":
                    service = query.IsDecsending ? service.OrderByDescending(x => x.EstimatedPrice) :
                        service.OrderBy(x => x.EstimatedPrice);
                    break;
                case "estimatedduration":
                    service = query.IsDecsending ? service.OrderByDescending(x => x.EstimatedDuration) :
                        service.OrderBy(x => x.EstimatedDuration);
                    break;
                default:
                    service = query.IsDecsending ? service.OrderByDescending(x => x.CreatedAt) :
                        service.OrderBy(x => x.CreatedAt);
                    break;
            }
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            var data = await service.Skip(skipNumber).Take(query.PageSize).ToListAsync();
            return new PagedResultDto<Service>
            {
                PageSize = query.PageSize,
                PageNumber = query.PageNumber,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
                Items = data
            };
        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true : false; 
        }

        public async Task<bool> ServiceExists(int ServicId)
        {
            return await _context.Services.AnyAsync(x => x.Id == ServicId);
        }

        public async Task<bool> UpdateService(Service service)
        {
            service.UpdateAt = DateTime.UtcNow;
            _context.Update(service);
            return await Save();
        }
        public async Task<bool> ServiceNameExistsAsync (string name)
        {
            return await _context.Services.AnyAsync(x => x.Name.ToUpper() == name.ToUpper());

        }
    }
}
