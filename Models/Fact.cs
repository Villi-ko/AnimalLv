using System.ComponentModel.DataAnnotations;

namespace AnimalsApp.Models
{
    public class Fact
    {
        public int Id { get; set; }

        [Required]
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        [Required, MaxLength(500)]
        public string Text { get; set; } = "";
    }
}
