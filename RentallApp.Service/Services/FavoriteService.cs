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
    public class FavoriteService : GenericService<Favorite>, IFavoriteService
    {
        public FavoriteService(IGenericRepository<Favorite> repository, IUnitOfWork unitOfWork)
            : base(repository, unitOfWork)
        {
        }

        public async Task<bool> ToggleFavoriteAsync(Guid userId, Guid productId)
        {
            // GenericService'ten gelen Where metodu ile mevcut kayıt var mı bakıyoruz
            var existing = await _repository.Where(x => x.UserId == userId && x.ProductId == productId)
                                            .FirstOrDefaultAsync();

            if (existing != null)
            {
                // Varsa sil
                await RemoveAsync(existing);
                return false; // Artık favori değil
            }
            else
            {
                // Yoksa ekle
                await AddAsync(new Favorite { UserId = userId, ProductId = productId });
                return true; // Favori oldu
            }
        }

        public async Task<List<FavoriteListDto>> GetUserFavoritesAsync(Guid userId)
        {
            throw new ClientSideException("Ürün yayından kaldırılmış.");
            //// Product ve ProductImages'ı dahil ederek (Include) veritabanından çekiyoruz
            //return await _repository.Where(f => f.UserId == userId)
            //    .Include(f => f.Product)
            //        .ThenInclude(p => p.ProductImages)
            //    .Select(f => new FavoriteListDto
            //    {
            //        ProductId = f.ProductId,
            //        ProductName = f.Product.Name,
            //        Price = f.Product.PricePerDay,
            //        // İlk görseli getiriyoruz, yoksa boş string
            //        MainImageUrl = f.Product.ProductImages.FirstOrDefault().Path ?? ""
            //    })
            //    .ToListAsync();
        }

        public async Task<bool> IsFavoriteAsync(Guid userId, Guid productId)
        {
            // GenericService'ten gelen AnyAsync metodu
            return await AnyAsync(x => x.UserId == userId && x.ProductId == productId);
        }
    }
}
