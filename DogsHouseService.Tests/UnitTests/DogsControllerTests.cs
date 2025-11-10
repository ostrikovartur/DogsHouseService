using DogsHouseService.Controllers;
using DogsHouseService.Models;
using DogsHouseService.Models.DTO;
using DogsHouseService.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DogsHouseService.Tests.UnitTests
{
    public class DogsControllerTests
    {
        private readonly Mock<IDogRepository> _mockRepo;
        private readonly DogsController _controller;

        public DogsControllerTests()
        {
            _mockRepo = new Mock<IDogRepository>();

            _controller = new DogsController(_mockRepo.Object);
        }

        [Fact]
        public async Task CreateDog_WithValidData_Returns201Created()
        {
            var newDogDTO = new DogCreateDTO
            {
                Name = "TestDog",
                Color = "Black",
                TailLength = 10,
                Weight = 10
            };

            _mockRepo.Setup(repo => repo.GetDogByNameAsync(newDogDTO.Name))
                .ReturnsAsync((Dog)null); 

            var result = await _controller.CreateDog(newDogDTO);

            var actionResult = Assert.IsType<CreatedAtActionResult>(result);

            var returnedDog = Assert.IsType<Dog>(actionResult.Value);
            Assert.Equal(newDogDTO.Name, returnedDog.Name);

            _mockRepo.Verify(repo => repo.CreateDogAsync(It.IsAny<Dog>()), Times.Once());
        }

        [Fact]
        public async Task CreateDog_WhenNameExists_Returns409Conflict()
        {
            var newDogDTO = new DogCreateDTO { Name = "Neo", Color = "Black", TailLength = 10, Weight = 10 };

            _mockRepo.Setup(repo => repo.GetDogByNameAsync(newDogDTO.Name))
                .ReturnsAsync(new Dog { Name = "Neo" });

            var result = await _controller.CreateDog(newDogDTO);

            Assert.IsType<ConflictObjectResult>(result);

            _mockRepo.Verify(repo => repo.CreateDogAsync(It.IsAny<Dog>()), Times.Never());
        }

        [Fact]
        public async Task CreateDog_WithNegativeWeight_Returns400BadRequest()
        {
            var newDogDTO = new DogCreateDTO { Name = "BadDog",Color = "Black", Weight = -5, TailLength = 10 };

            _controller.ModelState.AddModelError("Weight", "Weight cannot be negative");

            var result = await _controller.CreateDog(newDogDTO);

            Assert.IsType<BadRequestObjectResult>(result);

            _mockRepo.Verify(repo => repo.GetDogByNameAsync(It.IsAny<string>()), Times.Never());
            _mockRepo.Verify(repo => repo.CreateDogAsync(It.IsAny<Dog>()), Times.Never());
        }
    }
}
