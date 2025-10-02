using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentallApp.Core.Services;
using RentallApp.Entity.Entites;

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubCategoryController : ControllerBase
    {
        private readonly ISubCategoryService _SubCategoryService;

        public SubCategoryController(ISubCategoryService subCategoryService)
        {
            _SubCategoryService = subCategoryService;
        }


        [HttpPost("AddSubCategories")]
        public async Task<IActionResult> AddSubCategories(Guid MainCategoryId, string SubCategoryName)
        {

            SubCategory subCategory = new SubCategory();
            subCategory.Name = SubCategoryName;
            subCategory.MainCategoryId = MainCategoryId;
            await _SubCategoryService.AddAsync(subCategory);
            return Ok();
        }
    }
}
