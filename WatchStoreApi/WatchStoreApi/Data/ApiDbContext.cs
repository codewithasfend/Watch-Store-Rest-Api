using Microsoft.EntityFrameworkCore;
using WatchStoreApi.Models;

namespace WatchStoreApi.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) 
        {
            
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Luxury" },
                new Category { Id = 2, Name = "Smart" },
                new Category { Id = 3, Name = "Digital" },
                new Category { Id = 4, Name = "Classic" }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(

                new Product
                {
                    Id = 1,
                    Name = "Doroly",
                    Description = "Sveston doroly is a gents stainless steel watch having 38mm dial and comes with luxury watch case",
                    ImageUrl = "c83f3c45-9a69-49ea-ac0a-120caea075d9.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 799.99m,
                    CategoryId = 1
                },

                new Product
                {
                    Id = 2,
                    Name = "Aristos",
                    Description = "Sveston aristos is a gents stainless-steel watch having 38mm dial and comes with luxury watch case",
                    ImageUrl = "7805c732-7807-4b8f-b10d-0bfc702d3443.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 749.99m,
                    CategoryId = 1
                },

                new Product
                {
                    Id = 3,
                    Name = "Modicci",
                    Description = "Sveston modicci is the perfect choice for the modern men, featuring a 39mm stainless steel dial and arriving in a luxury watch case.",
                    ImageUrl = "120efd71-0fdc-4ac8-8170-b1cc9bebacd7.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 849.99m,
                    CategoryId = 1
                },

                new Product
                {
                    Id = 4,
                    Name = "Aurum",
                    Description = "Sveston aurum automatic watch for men featuring a 36mm stainless steel design this automatic timepiece effortlessly combines sophistication with functionality it comes in a luxury watch case",
                    ImageUrl = "ea02c06d-7a4f-4806-aa17-9c4d836f7714.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 949.99m,
                    CategoryId = 1
                },

                new Product
                {
                    Id = 5,
                    Name = "Aeri",
                    Description = "Sveston Aeri is a chic and modern stainless steel watch designed for women featuring a sleek 29mm dial and elegantly presented in a luxury watch case for a sophisticated touch",
                    ImageUrl = "146c4329-9e66-4c95-a2d0-a883114fe0fc.jpg",
                    Material = "Steel",
                    Gender = "Female",
                    Price = 649.99m,
                    CategoryId = 1
                },

                new Product
                {
                    Id = 6,
                    Name = "Hope",
                    Description = "Sveston hope is a feminine stainless-steel watch having 21mm dial comes with luxury watch case",
                    ImageUrl = "7bd94c1d-d56f-408e-8d19-2b59558bf95a.jpg",
                    Material = "Steel",
                    Gender = "Female",
                    Price = 699.99m,
                    CategoryId = 1
                },

                new Product
                {
                    Id = 7,
                    Name = "Torque Chain",
                    Description = "Torque chain is a stainless-steel smart watch having 21mm dial comes with luxury watch case",
                    ImageUrl = "4015f2c5-748d-42a4-aa12-f80221443549.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 499.99m,
                    CategoryId = 2
                },

                new Product
                {
                    Id = 8,
                    Name = "Force Pro",
                    Description = "Force Pro is a smart watch having 21mm dial comes with rubber straps",
                    ImageUrl = "617e44e2-8607-4c24-996a-84b69d4ccd22.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 399.99m,
                    CategoryId = 2
                },

                new Product
                {
                    Id = 9,
                    Name = "Maxfit",
                    Description = "Maxfit smart watch is a unisex smart watch having 21mm dial comes with rubber straps",
                    ImageUrl = "c22d1bb0-530d-47ad-95be-a628203aa6cc.jpg",
                    Material = "Steel",
                    Gender = "Unisex",
                    Price = 299.99m,
                    CategoryId = 2
                },

                new Product
                {
                    Id = 10,
                    Name = "Valentina",
                    Description = "Valentina is a feminine smart watch having 21mm dial comes with rubber straps",
                    ImageUrl = "c751821a-3a5b-47c0-a959-df1e417bb6eb.jpg",
                    Material = "Steel",
                    Gender = "Female",
                    Price = 249.99m,
                    CategoryId = 2
                },

                new Product
                {
                    Id = 11,
                    Name = "Ace",
                    Description = "Ace smart watch is a feminine smart watch having 21mm dial comes with rubber straps",
                    ImageUrl = "4d78d7d9-0212-431d-9849-4d6b7a722dc1.jpg",
                    Material = "Steel",
                    Gender = "Female",
                    Price = 349.99m,
                    CategoryId = 2
                },

                new Product
                {
                    Id = 12,
                    Name = "Favous",
                    Description = "The Sveston Favous is a distinguished men's watch, featuring a 46mm dial and a genuine leather strap. It comes presented in a luxurious watch case",
                    ImageUrl = "6c742a50-3a6a-4ffb-b274-3fbecb0a01d2.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 899.99m,
                    CategoryId = 3
                },

                new Product
                {
                    Id = 13,
                    Name = "Highlight",
                    Description = "The Sveston Highlight is a sophisticated men's stainless steel watch, featuring a 41mm dial and presented in a luxury watch case.",
                    ImageUrl = "8f35477e-36f1-4700-aa40-5c7292501fb4.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 999.99m,
                    CategoryId = 3
                },

                new Product
                {
                    Id = 14,
                    Name = "Vanesio",
                    Description = "The Sveston Vanesio is a sophisticated men's stainless steel watch, featuring a 39mm dial and dual time functionality. It comes presented in a matching stainless steel watch case.",
                    ImageUrl = "f81ce64b-ad50-47a3-af75-6edc1b1b869d.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 999.99m,
                    CategoryId = 3
                },

                new Product
                {
                    Id = 15,
                    Name = "Diesel",
                    Description = "The Sveston Diesel is a robust men's stainless steel watch, featuring a 41mm dial and practical dual time functionality. It comes presented in a matching stainless steel watch case.",
                    ImageUrl = "c86adbbe-96f2-4904-887b-0db3a5d40f89.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 799.99m,
                    CategoryId = 3
                },

                new Product
                {
                    Id = 16,
                    Name = "Spectrum",
                    Description = "The Sveston Spectrum is a sophisticated men's gold watch, featuring a 41mm dial and presented in a matching titanium watch case.",
                    ImageUrl = "db056207-bcfb-4c05-b2c9-678fd9ae9ccc.jpg",
                    Material = "Gold",
                    Gender = "Male",
                    Price = 999.99m,
                    CategoryId = 4
                },

                new Product
                {
                    Id = 17,
                    Name = "Wondrous",
                    Description = "The Sveston Wondrous is a sophisticated men's platinum watch, featuring a 37mm dial and practical dual time functionality. It comes presented in a matching stainless steel watch case.",
                    ImageUrl = "02217dda-2723-447f-a96a-ca06f63f39d6.jpg",
                    Material = "Platinum",
                    Gender = "Male",
                    Price = 999.99m,
                    CategoryId = 4
                },

                new Product
                {
                    Id = 18,
                    Name = "Chrono",
                    Description = "The Sveston Chrono 1.0 is a high-performance gold watch for men, featuring a 34mm dial. It's designed for those who seek both elegance and functionality.",
                    ImageUrl = "7c7ef13f-2174-4b74-8704-ab88ff22641c.jpg",
                    Material = "Gold",
                    Gender = "Male",
                    Price = 999.99m,
                    CategoryId = 4
                },

                new Product
                {
                    Id = 19,
                    Name = "Ironman",
                    Description = "Sveston Ironman is designed for the contemporary man, boasting a 37mm stainless steel dial and presented in a luxury watch case",
                    ImageUrl = "116edfec-8d81-455a-a147-c92b8aaeba03.jpg",
                    Material = "Steel",
                    Gender = "Male",
                    Price = 899.99m,
                    CategoryId = 4
                },

                new Product
                {
                    Id = 20,
                    Name = "Royal",
                    Description = "The Sveston Royal is the perfect choice for the modern man, featuring a bronze dial and presented in a luxury watch case.",
                    ImageUrl = "cc710219-18f5-403c-87b7-0f60c3ae4fc0.jpg",
                    Material = "Bronze",
                    Gender = "Male",
                    Price = 599.99m,
                    CategoryId = 4
                }
            );

            base.OnModelCreating(modelBuilder);
        }

    }
}
