using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Services
{
    public interface IFavoriteService
    {
        // Favori ekle/çıkar (Toggle mantığı)
        Task<bool> ToggleFavoriteAsync(Guid userId, Guid productId);

        // Kullanıcının favorilerini listele
        Task<List<FavoriteListDto>> GetUserFavoritesAsync(Guid userId);

        // Favorilerde var mı kontrolü
        Task<bool> IsFavoriteAsync(Guid userId, Guid productId);
    }
}
