using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class User : BaseEntity
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Password { get; set; }
        public string? PhoneNumber { get; set; }

        public bool VerifyPhoneNumber { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }

        public DateTime? LastPasswordUpdateDate { get; set; }

        public bool EmailValidation { get; set; }

        public bool EmailNotification { get; set; }

        public ICollection<Product>? Products { get; set; }

        public ICollection<ProductComment>? ProductComments { get; set; }

        public ICollection<Favorite>? Favorites { get; set; }

        public ICollection<Cart>? Carts { get; set; }
    }
}
