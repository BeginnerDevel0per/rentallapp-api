using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Repository.Seeds
{
    // SeedData.cs
    using Bogus;
    using Microsoft.EntityFrameworkCore;
    using RentallApp.Entity.Entites;
    using RentallApp.Repository.Context;

    public static class RandomSeedData
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            if (await context.Users.AnyAsync())
            {
                Console.WriteLine("Database already seeded.");
                return;
            }


            var faker = new Faker("tr");
            var users = new List<User>();
            var mainCategories = new List<MainCategory>();
            var subCategories = new List<SubCategory>();
            var products = new List<Product>();
            var productComments = new List<ProductComment>();
            var productImages = new List<ProductImage>();
            var rentals = new List<Rental>();
            
            // --- USERS (100) ---
            //for (int i = 0; i < 100; i++)
            //{
            //    users.Add(new User
            //    {
            //        Id = Guid.NewGuid(),
            //        Name = faker.Name.FirstName(),
            //        Surname = faker.Name.LastName(),
            //        Email = faker.Internet.Email(),
            //        Password = faker.Internet.Password(),
            //        PhoneNumber = faker.Phone.PhoneNumber(),
            //        VerifyPhoneNumber = faker.Random.Bool(),
            //        EmailValidation = true,
            //        EmailNotification = true
            //    });
            //}

            // --- MAIN + SUB CATEGORIES ---
            for (int i = 0; i < 5; i++)
            {
                var main = new MainCategory
                {
                    Id = Guid.NewGuid(),
                    Name = faker.Commerce.Categories(1)[0],
                    SubCategories = new List<SubCategory>()
                };

                for (int j = 0; j < 5; j++)
                {
                    var sub = new SubCategory
                    {
                        Id = Guid.NewGuid(),
                        Name = faker.Commerce.Categories(1)[0],
                        MainCategoryId = main.Id
                    };
                    main.SubCategories.Add(sub);
                    subCategories.Add(sub);
                }

                mainCategories.Add(main);
            }

            // --- PRODUCTS (500) ---
            //for (int i = 0; i < 500; i++)
            //{
            //    var user = faker.PickRandom(users);
            //    var sub = faker.PickRandom(subCategories);
            //    var productId = Guid.NewGuid();

            //    var product = new Product
            //    {
            //        Id = productId,
            //        Name = faker.Commerce.ProductName(),
            //        Description = faker.Commerce.ProductDescription(),
            //        PricePerDay = faker.Random.Decimal(50, 500),
            //        Stock = faker.Random.Int(1, 50),
            //        IsAvailable = true,
            //        IsPublish = true,
            //        UserId = user.Id,
            //        SubCategories = new List<SubCategory> { sub },
            //        ProductImages = new List<ProductImage>(),
            //        ProductComments = new List<ProductComment>()
            //    };

            //    // 5 image
            //    for (int j = 0; j < 8; j++)
            //    {
            //        var image = new ProductImage
            //        {
            //            Id = Guid.NewGuid(),
            //            Path = faker.Image.PicsumUrl(),
            //            CreateDate = DateTime.Now
            //        };
            //        product.ProductImages.Add(image);
            //        productImages.Add(image);
            //    }
               

            //    // 2–4 comments
            //    int commentCount = faker.Random.Int(2, 4);
            //    for (int k = 0; k < commentCount; k++)
            //    {
            //        var reviewer = faker.PickRandom(users);
            //        var comment = new ProductComment
            //        {
            //            Id = Guid.NewGuid(),
            //            ProductId = productId,
            //            ReviewingUserId = reviewer.Id,
            //            Rating = faker.Random.Int(1, 5),
            //            Comment = faker.Lorem.Sentence()
            //        };
            //        product.ProductComments.Add(comment);
            //        productComments.Add(comment);
            //    }

            //    products.Add(product);
            //}

            // --- RENTALS (1000) ---
            //for (int i = 0; i < 1000; i++)
            //{
            //    var product = faker.PickRandom(products);
            //    var renter = faker.PickRandom(users);
            //    var startDate = faker.Date.Past(1);
            //    var endDate = startDate.AddDays(faker.Random.Int(1, 30));

            //    rentals.Add(new Rental
            //    {
            //        Id = Guid.NewGuid(),
            //        ProductId = product.Id,
            //        RenterId = renter.Id,
            //        Quantity = faker.Random.Int(1, 5),
            //        RentalStartDate = startDate,
            //        RentalEndDate = endDate,
            //        IsDay = faker.Random.Int(1, 50),
            //        TotalPrice = product.PricePerDay * faker.Random.Int(1, 5)
            //    });
            //}

            //context.Users.AddRange(users);
            context.MainCategories.AddRange(mainCategories);
            context.SubCategories.AddRange(subCategories);
            //context.Products.AddRange(products);
            //context.ProductComments.AddRange(productComments);
            //context.ProductImages.AddRange(productImages);
            //context.Rentals.AddRange(rentals);
            await context.SaveChangesAsync();
            Console.WriteLine("Seed data generation completed successfully.");
        }
    }
}
