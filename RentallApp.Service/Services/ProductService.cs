using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Helpers;
using RentallApp.Core.Repositories;
using RentallApp.Core.Services;
using RentallApp.Core.StorageService;
using RentallApp.Core.UnitOfWork;
using RentallApp.Entity.Entites;
using RentallApp.Repository.Repositories;
using RentallApp.Service.Exceptions;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Services
{
    public class ProductService : GenericService<Product>, IProductService
    {
        private readonly ISubCategoryService _subCategoryService;
        private readonly IStorageService _ProductImageStorageService;
        private readonly IGetInformationFromToken _GetInformationFromToken;
        private readonly IGenericService<Rental> _RentalService;
        private readonly IMapper _Mapper;
        private readonly IGenericService<ProductComment> _ProductCommentService;
        private readonly IProductRepository _ProductRepository;
        public ProductService(IProductRepository genericRepository, IUnitOfWork unitOfWork, ISubCategoryService subCategoryService, IStorageService productStorageImageService, IGetInformationFromToken getInformationFromToken, IMapper mapper, IGenericService<Rental> rentalService = null, IGenericService<ProductComment> productCommentService = null) : base(genericRepository, unitOfWork)
        {
            _ProductRepository = genericRepository;
            _subCategoryService = subCategoryService;
            _ProductImageStorageService = productStorageImageService;
            _GetInformationFromToken = getInformationFromToken;
            _Mapper = mapper;
            _RentalService = rentalService;
            _ProductCommentService = productCommentService;
        }

        public async Task<List<ProductCommentDto>> ProductComments(Guid ProductId)
        {
            var productComment = await _ProductCommentService.Where(x => x.ProductId == ProductId)
                .Include(x => x.ReviewingUser).ToListAsync();


            return _Mapper.Map<List<ProductCommentDto>>(productComment);
        }
        public async Task<PublishedProductDetailDto> PublishedProductDetail(Guid ProductId)
        {
            var product = await _ProductRepository.Where(x => x.Id == ProductId)
            .Include(x => x.ProductImages)
            .Include(x => x.Rentals)
            .Include(x => x.SubCategories)
            .Select(x => new PublishedProductDetailDto
            {
                Id = x.Id,
                CreateDate = x.CreateDate,
                Name = x.Name,
                Description = x.Description,
                IsPublish = x.IsPublish,
                PricePerDay = x.PricePerDay,
                IsAvailable = x.IsAvailable,
                Stock = x.Stock,
                ProductImages = _Mapper.Map<List<ProductImagesDto>>(x.ProductImages.ToList()),
                SubCategories = _Mapper.Map<List<SubCategoryDto>>(x.SubCategories.ToList()),
                CommentCount = x.ProductComments.Count,
                AverageRating = x.ProductComments.Any()
                    ? x.ProductComments.Average(c => (double?)c.Rating) ?? 0
                    : 0
            })
    .FirstOrDefaultAsync();
            if (product == null)
                throw new ClientSideException("Ürün Bulunamadı.");
            if (product != null && product.IsPublish == false)
                throw new ClientSideException("Ürün yayından kaldırılmış.");

            return product;
        }

        public async Task AddProduct(AddProductDto productDto)
        {

            Product product = new Product();
            product.Name = productDto.Name;
            product.UserId = _GetInformationFromToken.GetUserId();
            product.Description = productDto.Description;
            product.PricePerDay = productDto.PricePerDay;
            product.Stock = productDto.Stock;
            product.IsPublish = productDto.IsPublish;
            product.SubCategories = new List<SubCategory>();
            product.SubCategories.Add(await _subCategoryService.Where(x => x.Id == productDto.SubCategoryId).FirstAsync());



            product.ProductImages = new List<ProductImage>();

            for (int i = 0; i < productDto.Images.Count; i++)
            {
                var ImagePathName = await _ProductImageStorageService.UploadImageAsync(productDto.Images[i], "wwwroot/ProductImages");
                var Image = new ProductImage() { Path = ImagePathName };
                product.ProductImages.Add(Image);
            }

            await _ProductRepository.AddAsync(product);
            await _unitOfWork.CommitAsync();
        }

        public async Task ChangePublishState(Guid Id)
        {
            var userId = _GetInformationFromToken.GetUserId();
            var product = await _ProductRepository.Where(x => x.Id == Id && x.UserId == userId).FirstOrDefaultAsync();
            if (product == null)
                throw new ClientSideException("Ürün Bulunamadı.");
            product.IsPublish = !product.IsPublish;

            _repository.Update(product);
            await _unitOfWork.CommitAsync();


        }

        public async Task<Stream?> GetImage(Guid productId, string PathName)
        {
            var Image = await _ProductRepository.Where(x => x.Id == productId).Include(x => x.ProductImages).Select(x => x.ProductImages.FirstOrDefault(x => x.Path == PathName)).FirstOrDefaultAsync();

            if (Image == null)
                throw new ClientSideException("Resim Bulunamadı.");

            var yakala = _ProductImageStorageService.GetImage(PathName, "wwwroot/ProductImages");
            return yakala;
        }

        public async Task<List<ProductByUserDto>> GetProductsByUser()
        {

            var products = await _ProductRepository
    .Where(x => x.UserId == _GetInformationFromToken.GetUserId())
    .Include(x => x.ProductImages)
    .Include(x => x.SubCategories).OrderByDescending(x => x.CreateDate)
    .Select(x => new ProductByUserDto
    {
        Id = x.Id,
        Stock = x.Stock,
        CreateDate = x.CreateDate,
        IsAvailable = x.IsAvailable,
        UpdateDate = x.UpdateDate,
        IsPublish = x.IsPublish,
        Name = x.Name,
        ProductImages = _Mapper.Map<List<ProductImagesDto>>(x.ProductImages.ToList()),
        SubCategories = _Mapper.Map<List<SubCategoryDto>>(x.SubCategories.ToList()),
        PricePerDay = x.PricePerDay,

    })
    .ToListAsync();
            return products;
        }

        public async Task<ProductByUserDto> GetProductByUser(Guid ProductId)
        {
            var userId = _GetInformationFromToken.GetUserId();


            var productDto = await _ProductRepository.Where(x => x.Id == ProductId && x.UserId == userId)
                .Include(x => x.ProductImages)
                .Include(x => x.Rentals)
                .Include(x => x.SubCategories)
    .Select(x => new ProductByUserDto
    {
        Id = x.Id,
        CreateDate = x.CreateDate,
        Name = x.Name,
        Description = x.Description,
        IsPublish = x.IsPublish,
        PricePerDay = x.PricePerDay,
        IsAvailable = x.IsAvailable,
        Stock = x.Stock,
        ProductImages = _Mapper.Map<List<ProductImagesDto>>(x.ProductImages.ToList()),
        SubCategories = _Mapper.Map<List<SubCategoryDto>>(x.SubCategories.ToList()),
    })
    .FirstOrDefaultAsync();
            if (productDto == null)
                throw new ClientSideException("Ürün Bulunamadı.");


            return productDto;
        }

        public async Task<List<RentalDetailbyProductDto>> RentalDetailbyProduct(Guid ProductId)
        {

            var userId = _GetInformationFromToken.GetUserId();
            var rentals = await _RentalService.Where(x => x.ProductId == ProductId && x.Product.UserId == userId).Include(x => x.Product).Include(x => x.Renter).ToListAsync();


            return _Mapper.Map<List<RentalDetailbyProductDto>>(rentals);
        }


        public async Task<List<SubCategoryWithProductsDto>> GetTop10SubCategoriesWithProductsAsync()
        {
            return await _subCategoryService.GetTop10SubCategoriesWithProductsAsync();
        }

        public async Task SoftDeleteProduct(Guid ProductId)
        {
            var userId = _GetInformationFromToken.GetUserId();
            var product = await _ProductRepository.Where(x => x.Id == ProductId && x.UserId == userId).AnyAsync();
            if (!product)
                throw new ClientSideException("Ürün Bulunamadı.");
            await _repository.SoftDeleteAsync(ProductId);
            await _unitOfWork.CommitAsync();
        }

        public async Task<List<ProductDto>> ProductFilterAsync(
      string? mainCategorySlug,
      string? subCategorySlug,
      decimal? minPrice,
      decimal? maxPrice,
      string? sortBy)
        {
            // 1. Veriyi Repository'den çek
            var rawProducts = await _ProductRepository.GetFilteredProductsAsync(
                mainCategorySlug, subCategorySlug, minPrice, maxPrice, sortBy);

            // 2. İş kurallarını (Business Logic) uygula
            var validProducts = rawProducts
                .Where(p => p.IsPublish && p.Stock > 0)
                .ToList();

            // 3. DTO'ya dönüştür (Mapping)
            var productDtos = validProducts.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                PricePerDay = p.PricePerDay,
                AverageRating = p.ProductComments.Any() ? p.ProductComments.Average(c => c.Rating) : 0,
                CommentCount = p.ProductComments.Count(),
                ProductImages = p.ProductImages?.Select(img => new ProductImagesDto
                {
                    Path = img.Path
                }).ToList() ?? new List<ProductImagesDto>()
            }).ToList();

            return productDtos;
        }
    }
}
