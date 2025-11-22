
using AnimalsApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace AnimalsApp.Migrations
{
    [DbContext(typeof(AnimalsContext))]
    partial class AnimalsContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "9.0.10");

            modelBuilder.Entity("AnimalsApp.Models.Animal", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int?>("AvgLifespanYears")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Description")
                        .HasMaxLength(2000)
                        .HasColumnType("TEXT");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("TEXT");

                    b.Property<int>("SpeciesId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("SpeciesId");

                    b.ToTable("Animals");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            AvgLifespanYears = 10,
                            Name = "Suns",
                            SpeciesId = 1
                        },
                        new
                        {
                            Id = 2,
                            AvgLifespanYears = 15,
                            Name = "Kaķis",
                            SpeciesId = 2
                        },
                        new
                        {
                            Id = 3,
                            AvgLifespanYears = 5,
                            Name = "Zivs",
                            SpeciesId = 3
                        });
                });

            modelBuilder.Entity("AnimalsApp.Models.Fact", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("AnimalId")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Text")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("AnimalId");

                    b.ToTable("Facts");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            AnimalId = 1,
                            Text = "Suns tiek uzskatīts par cilvēka labāko draugu un ir pieradināts ~15 000 gadus atpakaļ."
                        },
                        new
                        {
                            Id = 2,
                            AnimalId = 2,
                            Text = "Kaķis ir pieradināts vairāk nekā 9500 gadus atpakaļ un palīdz cilvēkam ar kaitēkļiem."
                        },
                        new
                        {
                            Id = 3,
                            AnimalId = 3,
                            Text = "Zivis dzīvo gandrīz visos ūdensbaseinos no okeāna dzīlēm līdz kalnu avotiem."
                        });
                });

            modelBuilder.Entity("AnimalsApp.Models.Image", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("AnimalId")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Caption")
                        .HasMaxLength(140)
                        .HasColumnType("TEXT");

                    b.Property<string>("Url")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("AnimalId");

                    b.ToTable("Images");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            AnimalId = 1,
                            Caption = "Suns",
                            Url = "/img/dogs.jpg"
                        },
                        new
                        {
                            Id = 2,
                            AnimalId = 2,
                            Caption = "Kaķis",
                            Url = "/img/cats.jpg"
                        },
                        new
                        {
                            Id = 3,
                            AnimalId = 3,
                            Caption = "Zivs",
                            Url = "/img/fishes.jpg"
                        });
                });

            modelBuilder.Entity("AnimalsApp.Models.Source", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("AnimalId")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("TEXT");

                    b.Property<string>("Url")
                        .HasMaxLength(300)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("AnimalId");

                    b.ToTable("Sources");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            AnimalId = 1,
                            Title = "Wikipedia par suni"
                        },
                        new
                        {
                            Id = 2,
                            AnimalId = 2,
                            Title = "Wikipedia par kaķi"
                        },
                        new
                        {
                            Id = 3,
                            AnimalId = 3,
                            Title = "Wikipedia par zivīm"
                        });
                });

            modelBuilder.Entity("AnimalsApp.Models.Species", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("LatinName")
                        .HasMaxLength(200)
                        .HasColumnType("TEXT");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Species");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            LatinName = "Canis lupus familiaris",
                            Name = "Suns"
                        },
                        new
                        {
                            Id = 2,
                            LatinName = "Felis catus",
                            Name = "Kaķis"
                        },
                        new
                        {
                            Id = 3,
                            LatinName = "Pisces",
                            Name = "Zivs"
                        });
                });

            modelBuilder.Entity("AnimalsApp.Models.Animal", b =>
                {
                    b.HasOne("AnimalsApp.Models.Species", "Species")
                        .WithMany("Animals")
                        .HasForeignKey("SpeciesId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Species");
                });

            modelBuilder.Entity("AnimalsApp.Models.Fact", b =>
                {
                    b.HasOne("AnimalsApp.Models.Animal", "Animal")
                        .WithMany("Facts")
                        .HasForeignKey("AnimalId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Animal");
                });

            modelBuilder.Entity("AnimalsApp.Models.Image", b =>
                {
                    b.HasOne("AnimalsApp.Models.Animal", "Animal")
                        .WithMany("Images")
                        .HasForeignKey("AnimalId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Animal");
                });

            modelBuilder.Entity("AnimalsApp.Models.Source", b =>
                {
                    b.HasOne("AnimalsApp.Models.Animal", "Animal")
                        .WithMany("Sources")
                        .HasForeignKey("AnimalId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Animal");
                });

            modelBuilder.Entity("AnimalsApp.Models.Animal", b =>
                {
                    b.Navigation("Facts");

                    b.Navigation("Images");

                    b.Navigation("Sources");
                });

            modelBuilder.Entity("AnimalsApp.Models.Species", b =>
                {
                    b.Navigation("Animals");
                });
#pragma warning restore 612, 618
        }
    }
}
