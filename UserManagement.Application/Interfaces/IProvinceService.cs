using UserManagement.Application.DTOs.City;
using UserManagement.Application.DTOs.Province;

namespace UserManagement.Application.Interfaces
{
    public interface IProvinceService
    {
        Task<List<ProvinceDto>> GetAllAsync();
        Task<List<CityDto>> GetCitiesAsync(int provinceId);
    }

}
