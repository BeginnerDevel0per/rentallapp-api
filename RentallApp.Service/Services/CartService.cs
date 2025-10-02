using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Helpers;
using RentallApp.Core.Repositories;
using RentallApp.Core.Services;
using RentallApp.Core.UnitOfWork;
using RentallApp.Entity.Entites;
using RentallApp.Service.Exceptions;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.CartDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Services
{
    public class CartService : GenericService<Cart>, ICartService
    {
        private readonly IMapper _Mapper;
        private readonly IGetInformationFromToken getInformationFromToken;
        private readonly IProductService _ProductService;
        private readonly IGenericService<Rental> _RentalService;
        public CartService(IGenericRepository<Cart> genericRepository, IUnitOfWork unitOfWork, IMapper mapper, IGetInformationFromToken getInformationFromToken, IProductService productService, IGenericService<Rental> rentalService) : base(genericRepository, unitOfWork)
        {
            _Mapper = mapper;
            this.getInformationFromToken = getInformationFromToken;
            _ProductService = productService;
            _RentalService = rentalService;
        }

        public async Task AddCartItem(AddCartDto dto)
        {
            if (dto.RentalStartDate >= dto.RentalEndDate)
                throw new ClientSideException("Başlangıç tarihi bitiş tarihinden büyük olamaz.");

            int available = await GetAvailableQuantity(dto.ProductId, dto.RentalStartDate, dto.RentalEndDate);
            if (available <= 0)
                throw new ClientSideException("Seçilen tarihlerde ürün müsait değil.");

            var userId = getInformationFromToken.GetUserId();

            // ✅ Sadece aynı ürün + aynı tarih aralığı için kontrol
            var existingCartItem = await _repository.Where(c =>
                c.ProductId == dto.ProductId &&
                c.UserId == userId &&
                c.RentalStartDate.Date == dto.RentalStartDate.Date &&
                c.RentalEndDate.Date == dto.RentalEndDate.Date).FirstOrDefaultAsync(
            );

            if (existingCartItem != null)
            {
                if (available <= 0)
                    throw new ClientSideException("Seçilen tarihlerde ürün müsait değil.");

                existingCartItem.Quantity++;
                _repository.Update(existingCartItem);
            }
            else
            {
                // ✅ Tarih farklı ise direkt yeni cart satırı ekle
                var cart = _Mapper.Map<Cart>(dto);
                cart.Quantity = 1;
                cart.UserId = userId;
                await _repository.AddAsync(cart);
            }

            await _unitOfWork.CommitAsync();
        }


        public async Task<List<CartDto>> GetCartItems()
        {
            var userId = getInformationFromToken.GetUserId();

            //var cart = await _repository.Where(x => x.UserId == userId).Include(x => x.Product).ThenInclude(p => p.ProductImages).ToListAsync();

            var cartDtos = await _repository
    .Where(x => x.UserId == userId)
    .Select(x => new CartDto
    {
        Id = x.Id,
        Product = new ProductForCartDto
        {
            Id = x.Product.Id,
            Name = x.Product.Name,
            PricePerDay = x.Product.PricePerDay,
            ProductImage = x.Product.ProductImages
                .OrderBy(img => img.CreateDate)
                .Select(img => img.Path)
                .FirstOrDefault()
        },
        RentalStartDate = x.RentalStartDate,
        RentalEndDate = x.RentalEndDate,
        Quantity = x.Quantity
    })
    .ToListAsync();
            return cartDtos;
        }

        public async Task SoftDeletCartItem(Guid CartId)
        {
            var userId = getInformationFromToken.GetUserId();
            var cartItem = await _repository.AnyAsync(x => x.Id == CartId && x.UserId == userId);
            if (!cartItem)
                throw new ClientSideException("Sepetteki öğe bulunamadı.");
            await _repository.SoftDeleteAsync(CartId);
            await _unitOfWork.CommitAsync();

        }

        public async Task UpdateCartItem(UpdateCartDto dto)
        {
            if (dto.Quantity <= 0)
                throw new ClientSideException("Quantity 1'den küçük olamaz.");

            var cart = await _repository.Where(c => c.Id == dto.Id && c.UserId == getInformationFromToken.GetUserId())
                .Include(c => c.Product)
                .FirstOrDefaultAsync();

            if (cart == null)
                throw new NotFoundException("Sepetteki öğe bulunamadı.");
            if (!cart.Product.IsPublish)
                throw new NotFoundException("Bu ürün yayından kaldırılmış olabilir.");

            int available = await GetAvailableQuantity(cart.ProductId, dto.RentalStartDate, dto.RentalEndDate, dto.Id);
            if (available < dto.Quantity)
                throw new ClientSideException($"Seçilen tarihlerde en fazla {available} adet ürün müsait.");

            // Güncelle
            cart.RentalStartDate = dto.RentalStartDate;
            cart.RentalEndDate = dto.RentalEndDate;
            cart.Quantity = dto.Quantity;

            _repository.Update(cart);
            await _unitOfWork.CommitAsync();
        }

        private async Task<int> GetAvailableQuantity(Guid productId, DateTime startDate, DateTime endDate, Guid? excludeCartId = null)
        {
            // Ürünü çek
            var product = await _ProductService
                .Where(p => p.Id == productId && p.IsPublish)
                .FirstOrDefaultAsync();

            if (product == null)
                throw new NotFoundException("Ürün bulunamadı.");

            // Kiralanmış stok
            var rented = await _RentalService
                .Where(r =>
                    r.ProductId == productId &&
                    startDate <= r.RentalEndDate &&
                    endDate >= r.RentalStartDate
                ).SumAsync(r => r.Quantity);

            // Sepetteki stok (aynı kullanıcıya ait)
            var userId = getInformationFromToken.GetUserId();
            var cartItems = await _repository
                .Where(c =>
                    c.ProductId == productId &&
                    c.UserId == userId &&
                    startDate <= c.RentalEndDate &&
                    endDate >= c.RentalStartDate &&
                    (excludeCartId == null || c.Id != excludeCartId)
                ).SumAsync(c => c.Quantity);

            return product.Stock - rented - cartItems;
        }
    }
}
