using RentalStore.Domain.Models;
using RentalStore.SharedKernel.Dto;
using Condition = RentalStore.Domain.Models.Condition;

namespace RentalStore.Infrastructure
{
    public class DataSeeder
    {
        public const string DefaultImageBaseUrl = "https://localhost:7269";

        private readonly RentalStoreDbContext _dbContext;
        private readonly string _imageBaseUrl;

        /// <param name="imageBaseUrl">Public URL of the admin panel (RentalStore.BlazorServer), which serves /images.</param>
        public DataSeeder(RentalStoreDbContext context, string? imageBaseUrl = null)
        {
            this._dbContext = context;
            this._imageBaseUrl = (string.IsNullOrWhiteSpace(imageBaseUrl) ? DefaultImageBaseUrl : imageBaseUrl).TrimEnd('/');
        }

        private string Img(string fileName) => $"{_imageBaseUrl}/images/{fileName}";

        public void Seed()
        {
            // Create the schema on first run and seed demo data only into an empty database,
            // so data entered in the app survives restarts.
            _dbContext.Database.EnsureCreated();

            if (_dbContext.Database.CanConnect())
            {
                if (!_dbContext.Categories.Any())
                {
                    var categories = new List<Category>
                {
                    new Category { CategoryName = "Downhill skis", Description = "Alpine skiing equipment", ImageUrl = Img("default_skis.png") },
                    new Category { CategoryName = "Bicycles", Description = "Mountain and road bikes", ImageUrl = Img("default_bicycle.png") },
                    new Category { CategoryName = "Cross-country skis", Description = "Cross-country skiing equipment", ImageUrl = Img("run_skis.png") },
                    new Category { CategoryName = "Snowboards", Description = "Snowboarding equipment", ImageUrl = Img("snowboard.png") },
                    new Category { CategoryName = "Kayaks", Description = "Kayaking equipment", ImageUrl = Img("default_kayak.png") },
                    new Category { CategoryName = "Inline skates", Description = "Inline skating equipment", ImageUrl = Img("default_rollerblades.png") },
                    new Category { CategoryName = "Ice skates", Description = "Ice skating equipment", ImageUrl = Img("default_skates.png") },
                    new Category { CategoryName = "Scooters", Description = "Kick and electric scooters", ImageUrl = Img("default_scooter.png") },
                    new Category { CategoryName = "Tents", Description = "Camping equipment", ImageUrl = Img("default_tent.png") },
                    new Category { CategoryName = "Climbing gear", Description = "Climbing equipment", ImageUrl = Img("default_hike.png") }
                };
                    _dbContext.Categories.AddRange(categories);
                    _dbContext.SaveChanges();
                }

                if (!_dbContext.Equipments.Any())
                {
                    var equipments = new List<Equipment>();

                    var categories = _dbContext.Categories.ToList();

                    equipments.AddRange(new List<Equipment>
                {
                    new Equipment
                    {
                        Name = "Women's downhill skis",
                        CategoryId = categories.First(c => c.CategoryName == "Downhill skis").CategoryId,
                        Description = "Fast, responsive women's skis for groomed slopes.",
                        Brand = "ROSSIGNOL",
                        Model = "Nova 6",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 15,
                        PricePerDay = 200,
                        ImageUrl = Img("women_skis.png")
                    },
                    new Equipment
                    {
                        Name = "Men's downhill skis",
                        CategoryId = categories.First(c => c.CategoryName == "Downhill skis").CategoryId,
                        Description = "Fast, stable men's skis for carving on groomed slopes.",
                        Brand = "Atomic",
                        Model = "Redster",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 10,
                        PricePerDay = 210,
                        ImageUrl = Img("men_skis.png")
                    },
                    new Equipment
                    {
                        Name = "Mountain bike",
                        CategoryId = categories.First(c => c.CategoryName == "Bicycles").CategoryId,
                        Description = "Comfortable, lightweight mountain bike for trails.",
                        Brand = "Kross",
                        Model = "Hexagon 6.0",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 15,
                        PricePerDay = 170,
                        ImageUrl = Img("specific_bicycle2.png")
                    },
                    new Equipment
                    {
                        Name = "Road bike",
                        CategoryId = categories.First(c => c.CategoryName == "Bicycles").CategoryId,
                        Description = "Fast road bike for paved roads.",
                        Brand = "Giant",
                        Model = "TCR Advanced",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 12,
                        PricePerDay = 200,
                        ImageUrl = Img("specific_bicycle.png")
                    },
                    new Equipment
                    {
                        Name = "Cross-country skis",
                        CategoryId = categories.First(c => c.CategoryName == "Cross-country skis").CategoryId,
                        Description = "Skis built for long-distance cross-country runs.",
                        Brand = "Fischer",
                        Model = "Twin Skin Pro",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 10,
                        PricePerDay = 150,
                        ImageUrl = Img("run_skis.png")
                    },
                    new Equipment
                    {
                        Name = "Snowboard",
                        CategoryId = categories.First(c => c.CategoryName == "Snowboards").CategoryId,
                        Description = "All-mountain snowboard for beginners and advanced riders.",
                        Brand = "Burton",
                        Model = "Custom",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 20,
                        PricePerDay = 220,
                        ImageUrl = Img("snowboard.png")
                    },
                    new Equipment
                    {
                        Name = "Two-person kayak",
                        CategoryId = categories.First(c => c.CategoryName == "Kayaks").CategoryId,
                        Description = "Stable two-person kayak for lakes and rivers.",
                        Brand = "Intex",
                        Model = "Explorer K2",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 8,
                        PricePerDay = 250,
                        ImageUrl = Img("specific_kayak.png")
                    },
                    new Equipment
                    {
                        Name = "Fitness inline skates",
                        CategoryId = categories.First(c => c.CategoryName == "Inline skates").CategoryId,
                        Description = "Comfortable skates for recreation and fitness.",
                        Brand = "Rollerblade",
                        Model = "Macroblade 80",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 25,
                        PricePerDay = 100,
                        ImageUrl = Img("specific_rollerblades.png")
                    },
                    new Equipment
                    {
                        Name = "Hockey skates",
                        CategoryId = categories.First(c => c.CategoryName == "Ice skates").CategoryId,
                        Description = "Professional hockey skates for games and recreational skating.",
                        Brand = "Bauer",
                        Model = "Vapor X2.9",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 18,
                        PricePerDay = 120,
                        ImageUrl = Img("specific_skates.png")
                    },
                    new Equipment
                    {
                        Name = "Electric scooter",
                        CategoryId = categories.First(c => c.CategoryName == "Scooters").CategoryId,
                        Description = "Electric scooter for getting around the city quickly.",
                        Brand = "Xiaomi",
                        Model = "Mi Electric Scooter",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 20,
                        PricePerDay = 80,
                        ImageUrl = Img("specific_scooter.png")
                    },
                    new Equipment
                    {
                        Name = "Two-person tent",
                        CategoryId = categories.First(c => c.CategoryName == "Tents").CategoryId,
                        Description = "Lightweight two-person tent that pitches in seconds.",
                        Brand = "Quechua",
                        Model = "2 Seconds",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 15,
                        PricePerDay = 50,
                        ImageUrl = Img("specific_tent.png")
                    },
                    new Equipment
                    {
                        Name = "Climbing helmet",
                        CategoryId = categories.First(c => c.CategoryName == "Climbing gear").CategoryId,
                        Description = "Adjustable, certified climbing helmet.",
                        Brand = "Petzl",
                        Model = "Meteor",
                        Availability = true,
                        Condition = Condition.New,
                        QuantityInStock = 30,
                        PricePerDay = 30,
                        ImageUrl = Img("specific_hike.png")
                    }
                    });
                    _dbContext.Equipments.AddRange(equipments);
                    _dbContext.SaveChanges();
                }
                    

                    if (!_dbContext.Rentals.Any())
                {
                    var rental1 = new Rental
                    {
                        RentalDate = DateTime.Now,
                        ReturnDate = DateTime.Now.AddDays(7),
                        Status = RentalStatus.Active,
                        CustomerName = "Karina",
                        CustomerSurname = "Krotkiewicz",
                        CustomerEmail = "karina@example.com",
                        CustomerPhone = "600100200",
                        Total = (2 * 200 + 1 * 210) * 7,
                        Details = new List<RentalDetail>
                    {
                        new RentalDetail
                        {
                            EquipmentId = 1, 
                            Count = 2,
                        },
                        new RentalDetail
                        {
                            EquipmentId = 2, 
                            Count = 1,
                        }
                    }
                    };

                    var rental2 = new Rental
                    {
                        RentalDate = DateTime.Now.AddDays(-10),
                        ReturnDate = DateTime.Now.AddDays(-3),
                        Status = RentalStatus.Completed,
                        CustomerName = "Jan",
                        CustomerSurname = "Kowalski",
                        CustomerEmail = "jan@example.com",
                        CustomerPhone = "123456789",
                        Total = (170 + 200) * 7,
                        Details = new List<RentalDetail>
                    {
                        new RentalDetail
                        {
                            EquipmentId = 3, 
                            Count = 1,
                        },
                        new RentalDetail
                        {
                            EquipmentId = 4, 
                            Count = 1,
                        }
                    }
                    };

                    _dbContext.Rentals.AddRange(rental1, rental2);
                    _dbContext.SaveChanges();
                }
            }
        }
    }
}
