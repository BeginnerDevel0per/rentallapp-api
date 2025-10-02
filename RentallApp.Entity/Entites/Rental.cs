using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class Rental : BaseEntity
    {
        public Guid ProductId { get; set; } // FK
        public Product Product { get; set; } // Navigation

        public Guid RenterId { get; set; }

        public User Renter { get; set; }  // FK olan RenterId'nin karşılığı

        public int Quantity { get; set; }

        public int IsDay { get; set; }

        public DateTime RentalStartDate { get; set; }

        public DateTime RentalEndDate { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
