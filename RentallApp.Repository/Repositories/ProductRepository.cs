using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Repositories;
using RentallApp.Entity.Entites;
using RentallApp.Repository.Context;
using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Repository.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<ProductDto>> ProductFilter(
     string? mainCategory,
     string? subCategory,
     decimal? minPrice,
     decimal? maxPrice,
     string? sortBy // lowPrice, highPrice, newest, rating
 )
        {
            var query = _dbContext.Products
                .Include(p => p.SubCategories)
                    .ThenInclude(sc => sc.MainCategory)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductComments)
                .Include(p => p.Rentals)
                .AsQueryable();

            // Ana kategori
            if (!string.IsNullOrWhiteSpace(mainCategory))
            {
                var mainCatTrimmed = mainCategory.Trim().ToLower();
                query = query.Where(p => p.SubCategories
                    .Any(sc => sc.MainCategory != null &&
                               sc.MainCategory.Name.Trim().ToLower() == mainCatTrimmed));
            }

            // Alt kategori
            if (!string.IsNullOrWhiteSpace(subCategory))
            {
                var subCatTrimmed = subCategory.Trim().ToLower();
                query = query.Where(p => p.SubCategories
                    .Any(sc => sc.Name.ToLower() == subCatTrimmed));
            }
            // Fiyat aralığı
            if (minPrice.HasValue)
                query = query.Where(p => p.PricePerDay >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.PricePerDay <= maxPrice.Value);



            // Yayında ve stokta olanlar
            query = query.Where(p => p.IsPublish && p.Stock > 0);

            // Sıralama
            query = sortBy switch
            {
                "lowPrice" => query.OrderBy(p => p.PricePerDay),
                "highPrice" => query.OrderByDescending(p => p.PricePerDay),
                "newest" => query.OrderByDescending(p => p.CreateDate),
                "rating" => query.OrderByDescending(p => p.ProductComments.Any()
                                        ? p.ProductComments.Average(c => c.Rating)
                                        : 0),
                _ => query.OrderByDescending(p => p.CreateDate) // default: en yeni
            };

            // Dto'ya map
            var products = await query
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PricePerDay = p.PricePerDay,
                    AverageRating = p.ProductComments.Any()
                        ? p.ProductComments.Average(c => c.Rating)
                        : 0,
                    CommentCount = p.ProductComments.Count(),
                    ProductImages = p.ProductImages != null
                        ? p.ProductImages.Select(img => new ProductImagesDto
                        {
                            Path = img.Path
                        }).ToList()
                        : new List<ProductImagesDto>()
                })
                .ToListAsync();

            return products;
        }

    }
}
