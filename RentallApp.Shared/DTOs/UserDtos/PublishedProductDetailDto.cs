using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs.UserDtos
{
    public class PublishedProductDetailDto
    {
        public Guid Id { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime? UpdateDate { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public int Stock { get; set; }

        public decimal PricePerDay { get; set; }//günlük kiralama bedeli.

        public bool IsAvailable { get; set; }

        public bool IsPublish { get; set; }

        public int CommentCount { get; set; }

        public double AverageRating { get; set; }
        public List<ProductImagesDto> ProductImages { get; set; }


        public List<SubCategoryDto> SubCategories { get; set; }
    }
}
