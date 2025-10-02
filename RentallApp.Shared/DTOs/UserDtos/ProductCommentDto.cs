using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Shared.DTOs.UserDtos
{
    public class ProductCommentDto
    {
        public DateTime CreateDate { get; set; }
        public int Rating { get; set; }

        public string Comment { get; set; }

        public ProductCommentUserDto ReviewingUser { get; set; }

    }
}
