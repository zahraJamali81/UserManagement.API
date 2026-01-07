using UserManagement.Domain.Entities;

namespace UserManagement.Application.Interfaces
{
    public interface IProvinceRepository
    {
        Task<List<Province>> GetAllAsync();
        Task<List<City>> GetCitiesByProvinceIdAsync(int provinceId);
    }

}
