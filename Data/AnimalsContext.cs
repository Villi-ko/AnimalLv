using Microsoft.EntityFrameworkCore;
using AnimalsApp.Models;

namespace AnimalsApp.Data
{
    public class AnimalsContext : DbContext
    {
        public AnimalsContext(DbContextOptions<AnimalsContext> options) : base(options)
        {
        }

        public DbSet<Animal> Animals => Set<Animal>();
        public DbSet<Species> Species => Set<Species>();
        public DbSet<Fact> Facts => Set<Fact>();
        public DbSet<Image> Images => Set<Image>();
        public DbSet<Source> Sources => Set<Source>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Species>().HasData(
                new Species { Id = 1, Name = "Suns", LatinName = "Canis lupus familiaris" },
                new Species { Id = 2, Name = "Kaķis", LatinName = "Felis catus" },
                new Species { Id = 3, Name = "Zivs", LatinName = "Pisces" }
            );

            modelBuilder.Entity<Animal>().HasData(
                new Animal { Id = 1, Name = "Suns", AvgLifespanYears = 10, SpeciesId = 1 },
                new Animal { Id = 2, Name = "Kaķis", AvgLifespanYears = 15, SpeciesId = 2 },
                new Animal { Id = 3, Name = "Zivs", AvgLifespanYears = 5, SpeciesId = 3 }
            );

            modelBuilder.Entity<Fact>().HasData(
                new Fact { Id = 1, AnimalId = 1, Text = "Suns tiek uzskatīts par cilvēka labāko draugu un ir pieradināts ~15 000 gadus atpakaļ." },
                new Fact { Id = 2, AnimalId = 2, Text = "Kaķis ir pieradināts vairāk nekā 9500 gadus atpakaļ un palīdz cilvēkam ar kaitēkļiem." },
                new Fact { Id = 3, AnimalId = 3, Text = "Zivis dzīvo gandrīz visos ūdensbaseinos no okeāna dzīlēm līdz kalnu avotiem." }
            );

            modelBuilder.Entity<Image>().HasData(
                new Image { Id = 1, AnimalId = 1, Url = "/img/dogs.jpg", Caption = "Suns" },
                new Image { Id = 2, AnimalId = 2, Url = "/img/cats.jpg", Caption = "Kaķis" },
                new Image { Id = 3, AnimalId = 3, Url = "/img/fishes.jpg", Caption = "Zivs" }
            );

            modelBuilder.Entity<Source>().HasData(
                new Source { Id = 1, AnimalId = 1, Title = "Wikipedia par suni" },
                new Source { Id = 2, AnimalId = 2, Title = "Wikipedia par kaķi" },
                new Source { Id = 3, AnimalId = 3, Title = "Wikipedia par zivīm" }
            );
        }
    }
}
