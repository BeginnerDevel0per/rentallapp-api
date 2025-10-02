using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Services
{
    public interface IMainCategoryService : IGenericService<MainCategory>
    {
        Task<List<SubCategory>> GetSubCategoriesByMainCategory(Guid mainCategoryId);

        Task<List<SubCategory>> GetSubCategoriesByMainCategoryName(string mainCategoryName);
        Task<List<MainCategoryDto>> GetAllMainCategoriesAndSubCategories();
        Task<List<MainCategory>> GetMostClickedMainCategory();



    }
}
