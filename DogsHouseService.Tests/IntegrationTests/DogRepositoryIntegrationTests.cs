using DogsHouseService.Data;
using DogsHouseService.Models;
using DogsHouseService.Models.QueryParameters;
using DogsHouseService.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DogsHouseService.Tests.IntegrationTests
{
    public class DogRepositoryIntegrationTests
    {
        private ApplicationDbContext _context;
        private DogRepository _repository;

        private void SetupDatabase()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _context.Database.EnsureCreated();

            _context.Dogs.AddRange(
                new Dog { Id = 1, Name = "Charlie", Color = "brown", TailLength = 20, Weight = 30 },
                new Dog { Id = 2, Name = "Buddy", Color = "black", TailLength = 10, Weight = 25 },
                new Dog { Id = 3, Name = "Alpha", Color = "white", TailLength = 15, Weight = 50 },
                new Dog { Id = 4, Name = "Max", Color = "gold", TailLength = 25, Weight = 40 }
            );
            _context.SaveChanges();

            _repository = new DogRepository(_context);
        }

        [Fact]
        public async Task GetDogsAsync_SortsByWeightDesc_ReturnsHeaviestFirst()
        {
            SetupDatabase();
            var pagination = new PaginationParams { PageSize = 10, PageNumber = 1 };

            var result = (await _repository.GetDogsAsync("weight", "desc", pagination)).ToList();

            Assert.Equal("Alpha", result.First().Name);
            Assert.Equal(50, result.First().Weight);
            Assert.Equal(4, result.Count);
        }

        [Fact]
        public async Task GetDogsAsync_WithPage2AndSize1_ReturnsOnlySecondDog()
        {
            SetupDatabase();

            var pagination = new PaginationParams { PageSize = 1, PageNumber = 2 };

            var result = (await _repository.GetDogsAsync(null, null, pagination)).ToList();

            Assert.Single(result);

            Assert.Equal("Buddy", result.First().Name);
            Assert.Equal(2, result.First().Id);
        }

        [Fact]
        public async Task GetDogsAsync_WithInvalidAttribute_SortsByIdByDefault()
        {
            SetupDatabase();
            var pagination = new PaginationParams { PageSize = 10, PageNumber = 1 };

            var result = (await _repository.GetDogsAsync("zxcvbnm", "asc", pagination)).ToList();

            Assert.Equal(1, result.First().Id);
            Assert.Equal("Charlie", result.First().Name);
        }

        [Fact]
        public async Task GetDogsAsync_SortByNameAsc_ReturnsAlphabetical()
        {
            SetupDatabase();
            var pagination = new PaginationParams { PageSize = 10, PageNumber = 1 };

            var result = (await _repository.GetDogsAsync("name", "asc", pagination)).ToList();

            Assert.Equal("Alpha", result.First().Name);
            Assert.Equal("Max", result.Last().Name);
        }
    }
}
