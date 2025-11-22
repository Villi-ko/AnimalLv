using System.ComponentModel.DataAnnotations;

namespace AnimalsApp.Models
{
    public class Source
    {
        public int Id { get; set; }

        [Required]
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = "";

        [MaxLength(300)]
        public string? Url { get; set; }
    }
}
