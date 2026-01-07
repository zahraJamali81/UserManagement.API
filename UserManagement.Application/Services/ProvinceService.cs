using UserManagement.Application.DTOs.City;
using UserManagement.Application.DTOs.Province;
using UserManagement.Application.Interfaces;

namespace UserManagement.Application.Services
{
    public class ProvinceService : IProvinceService
    {
        private readonly IProvinceRepository _repository;

        public ProvinceService(IProvinceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProvinceDto>> GetAllAsync()
        {
            var provinces = await _repository.GetAllAsync();

            return provinces.Select(p => new ProvinceDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug
            }).ToList();
        }

        public async Task<List<CityDto>> GetCitiesAsync(int provinceId)
        {
            var cities = await _repository.GetCitiesByProvinceIdAsync(provinceId);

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
