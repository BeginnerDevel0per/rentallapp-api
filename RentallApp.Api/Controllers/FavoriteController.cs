using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentallApp.Core.Services;
using RentallApp.Shared.DTOs;
using System.Security.Claims;

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ⭐️ Tüm bu işlemler için kullanıcının giriş yapmış olması gerekir
    public class FavoriteController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        // Favoriye ekle / Çıkar (Toggle)
        [HttpPost("toggle")]
        public async Task<IActionResult> ToggleFavorite(Guid productId)
        {
            var userId = GetUserIdFromClaims();
            var result = await _favoriteService.ToggleFavoriteAsync(userId, productId);

            return Ok(CustomResponseDto<bool>.SuccessResponse(result));
        }

        // Kullanıcının favorilerini listele
        [HttpGet]
        public async Task<IActionResult> GetUserFavorites()
        {
            var userId = GetUserIdFromClaims();
            var result = await _favoriteService.GetUserFavoritesAsync(userId);

            return Ok(CustomResponseDto<List<FavoriteListDto>>.SuccessResponse(result));
        }

        // Ürün favorilerde mi kontrolü
        [HttpGet("check/{productId}")]
        public async Task<IActionResult> IsFavorite(Guid productId)
        {
            var userId = GetUserIdFromClaims();
            var result = await _favoriteService.IsFavoriteAsync(userId, productId);

            return Ok(CustomResponseDto<bool>.SuccessResponse(result));
        }

        // Helper: Token içinden UserId'yi alır
        private Guid GetUserIdFromClaims()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("Kullanıcı bilgisi bulunamadı.");

            return Guid.Parse(userIdClaim);
        }
    }
}
