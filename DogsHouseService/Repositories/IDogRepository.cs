using DogsHouseService.Models;
using DogsHouseService.Models.QueryParameters;

namespace DogsHouseService.Repositories
{
    public interface IDogRepository
    {
        Task<IEnumerable<Dog>> GetDogsAsync(string? attribute, string? order, PaginationParams pagination);

        Task<Dog?> GetDogByNameAsync(string name);

        Task CreateDogAsync(Dog dog);
    }
}
