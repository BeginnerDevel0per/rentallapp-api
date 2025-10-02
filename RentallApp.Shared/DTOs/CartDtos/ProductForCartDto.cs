using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs.CartDtos
{
    public class ProductForCartDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ProductImage { get; set; }
        public decimal PricePerDay { get; set; }
    }
}
