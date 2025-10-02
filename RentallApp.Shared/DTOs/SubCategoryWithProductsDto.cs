using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs
{
    public class SubCategoryWithProductsDto
    {
        public SubCategoryDto SubCategory { get; set; }

        public List<ProductDto> Products { get; set; }
    }
}
