
using Microsoft.EntityFrameworkCore;
using VetCare.DataAccess.Context;
using VetCare.Entities.Concrete;

namespace VetCare.DataAccess.SeedData
{
    public static class HospitalSeeder
    {
        public static async Task SeedAsync(
            VetCareDbContext context)
        {
            var speciesData = new Dictionary<string, string[]>
            {
                {
                    "Kedi",
                    new[]
                    {
                        "British Shorthair",
                        "British Longhair",
                        "Scottish Fold",
                        "Scottish Straight",
                        "Tekir",
                        "Van Kedisi",
                        "Ankara Kedisi",
                        "Siyam",
                        "Maine Coon",
                        "Persian",
                        "Ragdoll",
                        "Bengal",
                        "Sphynx",
                        "Russian Blue",
                        "Sarman",
                        "Melez",
                        "Diğer"
                    }
                },
                {
                    "Köpek",
                    new[]
                    {
                        "Golden Retriever",
                        "Labrador Retriever",
                        "Alman Kurdu",
                        "Kangal",
                        "Pomeranian",
                        "Poodle",
                        "Toy Poodle",
                        "Chihuahua",
                        "French Bulldog",
                        "English Bulldog",
                        "Siberian Husky",
                        "Beagle",
                        "Shih Tzu",
                        "Maltese Terrier",
                        "Yorkshire Terrier",
                        "Jack Russell Terrier",
                        "Cocker Spaniel",
                        "Border Collie",
                        "Doberman",
                        "Rottweiler",
                        "Akita Inu",
                        "Shiba Inu",
                        "Melez",
                        "Diğer"
                    }
                },
                {
                    "Kuş",
                    new[]
                    {
                        "Muhabbet Kuşu",
                        "Sultan Papağanı",
                        "Kanarya",
                        "Jako Papağanı",
                        "Cennet Papağanı",
                        "Forpus Papağanı",
                        "Ara Papağanı",
                        "Kakadu",
                        "Güvercin",
                        "Hint Bülbülü",
                        "Diğer"
                    }
                },
                {
                    "Tavşan",
                    new[]
                    {
                        "Hollanda Lop",
                        "Mini Lop",
                        "Ankara Tavşanı",
                        "Aslanbaş Tavşanı",
                        "Rex",
                        "Diğer"
                    }
                },
                {
                    "Hamster",
                    new[]
                    {
                        "Suriye Hamsteri",
                        "Roborovski",
                        "Campbell",
                        "Winter White",
                        "Çin Hamsteri",
                        "Diğer"
                    }
                },
                {
                    "Guinea Pig",
                    new[]
                    {
                        "American",
                        "Abyssinian",
                        "Peruvian",
                        "Skinny",
                        "Teddy",
                        "Diğer"
                    }
                },
                {
                    "Kaplumbağa",
                    new[]
                    {
                        "Kara Kaplumbağası",
                        "Kırmızı Yanaklı Su Kaplumbağası",
                        "Diğer"
                    }
                },
                {
                    "Sürüngen",
                    new[]
                    {
                        "Leopard Gecko",
                        "Sakallı Ejder",
                        "İguana",
                        "Bukalemun",
                        "Diğer"
                    }
                },
                {
                    "Diğer",
                    new[]
                    {
                        "Diğer"
                    }
                }
            };

            foreach (var item in speciesData)
            {
                var species = await context.Set<Species>()
                    .FirstOrDefaultAsync(x => x.Name == item.Key);

                if (species == null)
                {
                    species = new Species
                    {
                        Name = item.Key,
                        IsActive = true
                    };

                    await context.Set<Species>()
                        .AddAsync(species);

                    await context.SaveChangesAsync();
                }

                foreach (var breedName in item.Value)
                {
                    var exists = await context.Set<Breed>()
                        .AnyAsync(x =>
                            x.Name == breedName &&
                            x.SpeciesId == species.Id);

                    if (!exists)
                    {
                        await context.Set<Breed>()
                            .AddAsync(new Breed
                            {
                                Name = breedName,
                                SpeciesId = species.Id,
                                IsActive = true
                            });
                    }
                }

                await context.SaveChangesAsync();
            }
        }
    }
}
