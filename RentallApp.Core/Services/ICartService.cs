using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs.CartDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Services
{
    public interface ICartService : IGenericService<Cart>
    {
        Task AddCartItem(AddCartDto addCartDto);
        Task<List<CartDto>> GetCartItems();

        Task UpdateCartItem(UpdateCartDto updateCartDto);

        Task SoftDeletCartItem(Guid CartId);

    }
}
