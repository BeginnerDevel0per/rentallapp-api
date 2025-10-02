using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs
{
    public class AddProductDto
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public decimal PricePerDay { get; set; }//günlük kiralama bedeli.

        public int Stock { get; set; }

        public bool IsPublish { get; set; }
        public Guid SubCategoryId { get; set; }

        public List<IFormFile> Images { get; set; }
    }
}
