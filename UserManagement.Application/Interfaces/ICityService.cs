using UserManagement.Application.DTOs.City;

namespace UserManagement.Application.Interfaces
{
    public interface ICityService
    {
        Task<List<CityDto>> GetAllAsync();
    }

}
