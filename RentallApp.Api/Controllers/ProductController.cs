using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentallApp.Core.Services;
using RentallApp.Entity.Entites;
using RentallApp.Service.Services;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.UserDtos;

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _ProductService;

        public ProductController(IProductService productService)
        {
            _ProductService = productService;
        }

        [HttpGet("ProductsFilter")]
        public async Task<IActionResult> GetProductsFilter(string? mainCategory, string? subCategory, decimal? minPrice, decimal? maxPrice, string? sortBy)
        {// ürün getir

            return Ok(CustomResponseDto<List<ProductDto>>.SuccessResponse(await _ProductService.ProductFilterAsync(mainCategory, subCategory, minPrice, maxPrice, sortBy)));
        }

        [HttpGet("{Id}")]
        public async Task< IActionResult> GetById(Guid Id)
        {// ürün getir
          
            return Ok(CustomResponseDto<PublishedProductDetailDto>.SuccessResponse(await _ProductService.PublishedProductDetail(Id)));
        }

        [HttpGet("ProductComments")]
        public async Task<IActionResult> GetProductComments(Guid Id)
        {// ürün getir

            return Ok(CustomResponseDto<List<ProductCommentDto>>.SuccessResponse(await _ProductService.ProductComments(Id)));
        }

        [Authorize]
        [HttpGet("ProductDetail")]
        public async Task<IActionResult> GetProductById(Guid Id)
        {
            return Ok(CustomResponseDto<ProductByUserDto>.SuccessResponse(await _ProductService.GetProductByUser(Id)));
        }
        [HttpGet("SubCategoriesWithProducts")]
        public async Task<IActionResult> GetSubCategoriesWithProducts()
        {

            return Ok(CustomResponseDto<List<SubCategoryWithProductsDto>>.SuccessResponse(await _ProductService.GetTop10SubCategoriesWithProductsAsync()));
        }
        [HttpGet("RentalsByProduct")]
        [Authorize]
        public async Task<IActionResult> GetRentalsByProduct(Guid Id)
        {//tüm ürünleri getirme 
            return Ok(CustomResponseDto<List<RentalDetailbyProductDto>>.SuccessResponse(await _ProductService.RentalDetailbyProduct(Id)));
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProducts()
        {//tüm ürünleri getirme 
            return Ok(CustomResponseDto<List<ProductByUserDto>>.SuccessResponse(await _ProductService.GetProductsByUser()));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddProducts([FromForm] AddProductDto productDto)
        {//ürün ekleme
            await _ProductService.AddProduct(productDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> RemoveProducts(Guid Id)
        {//ürün silme
            await _ProductService.SoftDeleteProduct(Id);
            return Ok(CustomResponseDto.SuccessResponse());
        }

        [HttpGet("Filter")]
        public IActionResult FilterProduct()
        {//ürün filtreleme kısmı
            return Ok();
        }

        [HttpGet("GetByCategory")]
        public IActionResult GetByCategory()
        {//kategoriye göre ürün gelecek
            return Ok();
        }

        [HttpPut("ChangePublishState")]
        public async Task<IActionResult> ChangePublishState(Guid Id)
        {
            await _ProductService.ChangePublishState(Id);
            return Ok(CustomResponseDto.SuccessResponse());
        }

        [HttpGet("GetImage")]
        public async Task<IActionResult> GetImage(Guid Id, string PathName)
        {
            return Ok(await _ProductService.GetImage(Id, PathName));
        }


    }
}
