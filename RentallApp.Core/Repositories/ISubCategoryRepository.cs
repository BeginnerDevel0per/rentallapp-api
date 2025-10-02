using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Repositories
{
    public interface ISubCategoryRepository : IGenericRepository<SubCategory>
    {
        Task<List<SubCategoryWithProductsDto>> GetTop10SubCategoriesWithProductsAsync();
    }
}
