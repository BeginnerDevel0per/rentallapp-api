using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs.UserDtos
{
    public class RentalDto
    {
        public Guid Id { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid RenterId { get; set; }

        public DateTime RentalStartDate { get; set; }

        public DateTime RentalEndDate { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
