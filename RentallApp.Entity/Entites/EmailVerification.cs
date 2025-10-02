using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class EmailVerification :BaseEntity
    {
        public string VerificationCode { get; set; }

        public DateTime ExpiresAt { get; set; }

        public string SentEmail { get; set; }
        public bool IsVerified { get; set; } = false;
        public bool IsValid { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
