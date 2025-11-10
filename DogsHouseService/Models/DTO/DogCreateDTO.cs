using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DogsHouseService.Models.DTO
{
    public class DogCreateDTO
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Color is required.")]
        public string Color { get; set; }

        [Required(ErrorMessage = "Tail length is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Tail length cannot be negative.")]
        public double TailLength { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Weight cannot be negative.")]
        public double Weight { get; set; }
    }
}
