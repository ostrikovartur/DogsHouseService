using DogsHouseService.Data;
using DogsHouseService.Models;
using DogsHouseService.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace DogsHouseService.Repositories
{
    public class DogRepository : IDogRepository
    {
        private readonly ApplicationDbContext _context;

        public DogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateDogAsync(Dog dog)
        {
            await _context.Dogs.AddAsync(dog);
            await _context.SaveChangesAsync();
        }

        public async Task<Dog?> GetDogByNameAsync(string name)
        {
            return await _context.Dogs
                .FirstOrDefaultAsync(d => d.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<Dog>> GetDogsAsync(string? attribute, string? order, PaginationParams pagination)
        {
            var query = _context.Dogs.AsQueryable();

            if (!string.IsNullOrEmpty(attribute))
            {
                bool isDescending = order?.ToLower() == "desc";

                switch (attribute.ToLower())
                {
                    case "name":
                        query = isDescending ? query.OrderByDescending(d => d.Name) : query.OrderBy(d => d.Name);
                        break;
                    case "color":
                        query = isDescending ? query.OrderByDescending(d => d.Color) : query.OrderBy(d => d.Color);
                        break;
                    case "tail_length":
                    case "taillength":
                        query = isDescending ? query.OrderByDescending(d => d.TailLength) : query.OrderBy(d => d.TailLength);
                        break;
                    case "weight":
                        query = isDescending ? query.OrderByDescending(d => d.Weight) : query.OrderBy(d => d.Weight);
                        break;
                    default:
                        query = query.OrderBy(d => d.Id);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(d => d.Id);
            }

            query = query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            return await query.ToListAsync();
        }
    }
}
