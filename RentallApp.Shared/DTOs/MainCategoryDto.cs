using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs
{
    public class MainCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string Slug { get; set; }
        public List<SubCategoryDto> SubCategories { get; set; }
    }
}
