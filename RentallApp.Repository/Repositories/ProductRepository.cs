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
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<List<Product>> GetFilteredProductsAsync(
            string? mainCategorySlug,
            string? subCategorySlug,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortBy)
        {
            var query = _dbContext.Products
                .Include(p => p.SubCategories).ThenInclude(sc => sc.MainCategory)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductComments)
                .Include(p => p.Rentals)
                .AsQueryable();

            // SLUG üzerinden arama yapıyoruz (Çok daha performanslı)
            if (!string.IsNullOrWhiteSpace(mainCategorySlug))
                query = query.Where(p => p.SubCategories.Any(sc => sc.MainCategory.Slug == mainCategorySlug));

            if (!string.IsNullOrWhiteSpace(subCategorySlug))
                query = query.Where(p => p.SubCategories.Any(sc => sc.Slug == subCategorySlug));

            if (minPrice.HasValue)
                query = query.Where(p => p.PricePerDay >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.PricePerDay <= maxPrice.Value);

            // Sıralama
            query = sortBy switch
            {
                "lowPrice" => query.OrderBy(p => p.PricePerDay),
                "highPrice" => query.OrderByDescending(p => p.PricePerDay),
                "newest" => query.OrderByDescending(p => p.CreateDate),
                "rating" => query.OrderByDescending(p => p.ProductComments.Any() ? p.ProductComments.Average(c => c.Rating) : 0),
                _ => query.OrderByDescending(p => p.CreateDate)
            };

            return await query.ToListAsync();
        }
    }
}
