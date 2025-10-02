using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentallApp.Core.Services;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.CartDtos;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(CustomResponseDto<List<CartDto>>.SuccessResponse(await _cartService.GetCartItems()));
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddCartDto addCartDto)
        {
            await _cartService.AddCartItem(addCartDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCartDto updateCartDto)
        {
            await _cartService.UpdateCartItem(updateCartDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }
        [HttpDelete]
        public async Task<IActionResult> RemoveAsync(Guid Id)
        {
            await _cartService.SoftDeletCartItem(Id);
            return Ok(CustomResponseDto.SuccessResponse());
        }
    }
}
