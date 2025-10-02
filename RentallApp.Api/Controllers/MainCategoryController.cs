using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Services;
using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MainCategoryController : ControllerBase
    {

        private readonly IMainCategoryService _MainCategoryService;

        public MainCategoryController(IMainCategoryService mainCategoryService)
        {
            _MainCategoryService = mainCategoryService;

        }

        [HttpPost("AddMainCategories")]
        public async Task<IActionResult> AddMainCategories(string Name)
        {
            MainCategory mainCategory = new MainCategory();
            mainCategory.Name = Name;
            await _MainCategoryService.AddAsync(mainCategory);
            return Ok();
        }


        [HttpGet]
        public async Task<IActionResult> GetMainCategories()
        {
            return Ok(CustomResponseDto<IEnumerable<MainCategory>>.SuccessResponse(await _MainCategoryService.GetAllAsync()));
        }


        [HttpGet("MostClickedMainCategory")]
        public async Task<IActionResult> GetMostClickedMainCategory()
        {
            return Ok(await _MainCategoryService.GetMostClickedMainCategory());
        }

        [HttpGet("GetAllMainCategoriesAndSubCategories")]
        public async Task<IActionResult> GetSubCategories()
        {
            return Ok(CustomResponseDto<List<MainCategoryDto>>.SuccessResponse(await _MainCategoryService.GetAllMainCategoriesAndSubCategories()));
        }

        [HttpGet("{mainCategoryId}/SubCategories")]
        public async Task<IActionResult> GetSubCategoriesByMainCategoryId(Guid mainCategoryId)
        {

            return Ok(CustomResponseDto<List<SubCategory>>.SuccessResponse(await _MainCategoryService.GetSubCategoriesByMainCategory(mainCategoryId)));
        }
        [HttpGet("SubCategories")]
        public async Task<IActionResult> GetSubCategoriesByMainCategoryName(string mainCategoryName)
        {
            return Ok(CustomResponseDto<List<SubCategory>>.SuccessResponse(await _MainCategoryService.GetSubCategoriesByMainCategoryName(mainCategoryName)));
        }
    }
}
