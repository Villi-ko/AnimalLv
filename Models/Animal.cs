using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace AnimalsApp.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Required, MaxLength(80)]
        public string Name { get; set; } = "";

        [Range(0, 100)]
        public int? AvgLifespanYears { get; set; }
        [Required]
        public int SpeciesId { get; set; }
        public Species? Species { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        public ICollection<Image>? Images { get; set; }
        public ICollection<Fact>? Facts { get; set; }
        public ICollection<Source>? Sources { get; set; }
    }
}
