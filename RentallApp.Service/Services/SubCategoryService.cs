using RentallApp.Core.Repositories;
using RentallApp.Core.Services;
using RentallApp.Core.UnitOfWork;
using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Services
{
    public class SubCategoryService : GenericService<SubCategory>, ISubCategoryService
    {
        private readonly ISubCategoryRepository _SubCategoryRepository;
        public SubCategoryService(IGenericRepository<SubCategory> genericRepository, IUnitOfWork unitOfWork, ISubCategoryRepository subCategoryRepository) : base(genericRepository, unitOfWork)
        {
            _SubCategoryRepository = subCategoryRepository;
        }

        public Task<List<SubCategoryWithProductsDto>> GetTop10SubCategoriesWithProductsAsync()
        {
            return _SubCategoryRepository.GetTop10SubCategoriesWithProductsAsync();
        }
    }
}
