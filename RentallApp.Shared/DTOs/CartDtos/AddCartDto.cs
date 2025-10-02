using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs.CartDtos
{
    public class AddCartDto
    {
        public Guid ProductId { get; set; }
        public DateTime RentalStartDate { get; set; }
        public DateTime RentalEndDate { get; set; }

        public bool Insurance { get; set; }
    }
}
