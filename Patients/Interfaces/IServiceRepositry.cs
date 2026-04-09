using Patients.DTo;
using Patients.DTo.ServiceDTO;
using Patients.Models;

namespace Patients.Interfaces
{
    public interface IServiceRepositry
    {
        public Task<PagedResultDto<Service>> GetServices(ServiceFilterDto query);
        public Task<Service> GetService(int servicId);
        public Task<bool> ServiceExists(int ServicId);
        public Task<bool> CreateService(Service service);
        public Task<bool> UpdateService(Service service);
        public Task<bool> DeleteService(Service service);
        public Task<bool> ServiceNameExistsAsync(string name);
        public Task<bool> Save();
    }
}
