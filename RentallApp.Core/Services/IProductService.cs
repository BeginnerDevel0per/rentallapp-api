using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Services
{
    public interface IProductService : IGenericService<Product>
    {
        Task<List<ProductDto>> ProductFilterAsync(
       string? mainCategorySlug,
       string? subCategorySlug,
       decimal? minPrice,
       decimal? maxPrice,
       string? sortBy);
        Task<List<ProductCommentDto>> ProductComments(Guid ProductId);
        Task<PublishedProductDetailDto> PublishedProductDetail(Guid ProductId);
        Task<List<ProductByUserDto>> GetProductsByUser();
        Task AddProduct(AddProductDto productDto);

        Task SoftDeleteProduct(Guid ProductId);

        Task<ProductByUserDto> GetProductByUser(Guid ProductId);
        Task ChangePublishState(Guid ProductId);

        Task<List<RentalDetailbyProductDto>> RentalDetailbyProduct(Guid ProductId);

        Task<Stream?> GetImage(Guid ProductId, string PathName);


        Task<List<SubCategoryWithProductsDto>> GetTop10SubCategoriesWithProductsAsync();
    }
}
