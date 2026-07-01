using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class SubCategory :BaseEntity
    {
        public string Name { get; set; }

        public string Slug { get; set; } // Örn: "ev-esyasi"
        public Guid MainCategoryId { get; set; }
        public MainCategory MainCategory { get; set; }

        public ICollection<Product> Products { get; set; }

    }
}
