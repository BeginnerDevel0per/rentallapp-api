using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class ProductComment : BaseEntity
    {
        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; }

        public Guid ProductId { get; set; }

        public Product Product { get; set; }


        public Guid ReviewingUserId { get; set; } // Yorumu yapan kullanıcı

        public User ReviewingUser { get; set; }

    }
}
