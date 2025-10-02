using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public decimal PricePerDay { get; set; }//günlük kiralama bedeli.

        public bool IsAvailable { get; set; }
        public int Stock { get; set; }

        public bool IsPublish { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public ICollection<ProductImage>? ProductImages { get; set; }

        public ICollection<SubCategory>? SubCategories { get; set; }

        public ICollection<Rental>? Rentals { get; set; }

        public ICollection<ProductComment>? ProductComments { get; set; }
    }
}
