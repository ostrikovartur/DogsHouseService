using DogsHouseService.Models;
using DogsHouseService.Models.DTO;
using DogsHouseService.Models.QueryParameters;
using DogsHouseService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DogsHouseService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DogsController : ControllerBase
    {
        private readonly IDogRepository _dogRepository;
        public DogsController(IDogRepository dogRepository)
        {
            _dogRepository = dogRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dog>>> GetDogs(
                    [FromQuery] string? attribute,
                    [FromQuery] string? order,
                    [FromQuery] PaginationParams pagination)
        {
            var dogs = await _dogRepository.GetDogsAsync(attribute, order, pagination);
            return Ok(dogs);
        }

        [HttpPost]
        [Route("/dog")]
        public async Task<IActionResult> CreateDog([FromBody] DogCreateDTO dogDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingDog = await _dogRepository.GetDogByNameAsync(dogDTO.Name);
            if (existingDog != null)
            {
                return Conflict(new { message = $"Dog with name '{dogDTO.Name}' already exists." });
            }

            var newDog = new Dog
            {
                Name = dogDTO.Name,
                Color = dogDTO.Color,
                TailLength = dogDTO.TailLength,
                Weight = dogDTO.Weight
            };

            await _dogRepository.CreateDogAsync(newDog);

            return CreatedAtAction(nameof(GetDogs), new { id = newDog.Id }, newDog);
        }
    }
}
