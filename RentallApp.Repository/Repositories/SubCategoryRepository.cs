using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Repositories;
using RentallApp.Entity.Entites;
using RentallApp.Repository.Context;
using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Repository.Repositories
{
    public class SubCategoryRepository : GenericRepository<SubCategory>, ISubCategoryRepository
    {
        public SubCategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<SubCategoryWithProductsDto>> GetTop10SubCategoriesWithProductsAsync()
        { // bu sorgu çok tıklamaya göre getirilecek.
            var result = await _dbContext.SubCategories
                  .Include(psc => psc.Products)
              .Select(sc => new SubCategoryWithProductsDto
              {
                  SubCategory = new SubCategoryDto() { Name = sc.Name },
                  Products = sc.Products.Where(x => x.IsPublish == true)
                 .OrderByDescending(p => p.CreateDate)
                    .Take(10)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        CreateDate = p.CreateDate,
                        Description = p.Description,
                        Stock = p.Stock,
                        PricePerDay = p.PricePerDay,
                        IsAvailable = p.IsAvailable,
                        IsPublish = p.IsPublish,
                        ProductImages = p.ProductImages
                    .OrderBy(x => x.CreateDate)
                    .Take(1)
                    .Select(x => new ProductImagesDto
                    {
                        Path = x.Path
                    })
                    .ToList(),

                        CommentCount = p.ProductComments.Count,

                        AverageRating = p.ProductComments.Any()
                    ? p.ProductComments.Average(c => (double?)c.Rating) ?? 0
                    : 0
                    })
                    .ToList()
              })
              .OrderByDescending(sc => sc.Products.Count)
              .Take(2)
              .ToListAsync();

            return result;

        }
    }
}
