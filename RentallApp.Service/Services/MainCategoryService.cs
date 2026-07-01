using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Repositories;
using RentallApp.Core.Services;
using RentallApp.Core.UnitOfWork;
using RentallApp.Entity.Entites;
using RentallApp.Service.Exceptions;
using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Services
{
    public class MainCategoryService : GenericService<MainCategory>, IMainCategoryService
    {
        private readonly ISubCategoryService _subCategoryService;
        private readonly IMapper _Mapper;
        public MainCategoryService(IGenericRepository<MainCategory> genericRepository, IUnitOfWork unitOfWork, ISubCategoryService subCategoryService, IMapper mapper) : base(genericRepository, unitOfWork)
        {
            _subCategoryService = subCategoryService;
            _Mapper = mapper;
        }

        public async Task<List<MainCategoryDto>> GetAllMainCategoriesAndSubCategories()
        {
            var entities = await _repository.GetAll()
        .Include(mc => mc.SubCategories)
        .ToListAsync();

            var dto = _Mapper.Map<List<MainCategoryDto>>(entities);

            return dto;
        }

        public Task<List<MainCategory>> GetMostClickedMainCategory()
        {
            throw new NotImplementedException();
        }

        public async Task<List<SubCategory>> GetSubCategoriesByMainCategory(Guid mainCategoryId)
        {
            var subCategories = await _subCategoryService.Where(x => x.MainCategoryId == mainCategoryId).ToListAsync();

            if (subCategories == null)
                throw new ClientSideException("Kategori bulunamadı.");

            return subCategories;
        }

        public async Task<List<SubCategory>> GetSubCategoriesByMainCategoryName(string mainCategoryNameSlug)
        {
            var subCategories = await _subCategoryService.Where(x => x.MainCategory.Slug.ToLower() == mainCategoryNameSlug.ToLower()).ToListAsync();

            if (subCategories == null)
                throw new ClientSideException("Kategori bulunamadı.");

            return subCategories;
        }
    }
}
