using System.ComponentModel.DataAnnotations;

namespace AnimalsApp.Models
{
    public class Image
    {
        public int Id { get; set; }

        [Required]
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        [Required, MaxLength(200)]
        public string Url { get; set; } = "";

        [MaxLength(140)]
        public string? Caption { get; set; }
    }
}
