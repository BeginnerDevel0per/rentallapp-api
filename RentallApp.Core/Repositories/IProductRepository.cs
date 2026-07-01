using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetFilteredProductsAsync(
    string? mainCategory,
    string? subCategory,
    decimal? minPrice,
    decimal? maxPrice,
    string? sortBy // lowPrice, highPrice, newest, rating
);
    }
}
