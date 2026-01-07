using UserManagement.Domain.Entities;


namespace UserManagement.Application.Interfaces
{
    public interface ICityRepository
    {
        Task<List<City>> GetAllAsync();
    }

}
