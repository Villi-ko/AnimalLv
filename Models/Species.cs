using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace AnimalsApp.Models
{
    public class Species
    {
        public int Id { get; set; }

        [Required, MaxLength(80)]
        public string Name { get; set; } = "";

        [MaxLength(200)]
        public string? LatinName { get; set; }

        public ICollection<Animal>? Animals { get; set; }
    }
}
