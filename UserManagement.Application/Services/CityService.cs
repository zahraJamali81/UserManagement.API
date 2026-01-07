using UserManagement.Application.DTOs.City;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _repository;

        public CityService(ICityRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CityDto>> GetAllAsync()
        {
            var cities = await _repository.GetAllAsync();

            return cities.Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                ProvinceId = c.ProvinceId
            }).ToList();
        }
    }

}
