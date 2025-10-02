using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs.CartDtos
{
    public class CartDto
    {
        public Guid Id { get; set; }
        public ProductForCartDto Product { get; set; }

        public DateTime RentalStartDate { get; set; }

        public DateTime RentalEndDate { get; set; }

        public int Quantity { get; set; } 
    }
}
