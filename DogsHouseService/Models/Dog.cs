using System.ComponentModel.DataAnnotations;

namespace DogsHouseService.Models
{
    public class Dog
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Color { get; set; }

        [Range(0, double.MaxValue)]
        public double TailLength { get; set; }

        [Range(0, double.MaxValue)]
        public double Weight { get; set; }
    }
}