using Microsoft.AspNetCore.DataProtection;
using RentallApp.Core.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Securities
{
    public class DataHash : IDataHash
    {
        private readonly IDataProtectionProvider _dataProtectionProvider;

        public DataHash(IDataProtectionProvider dataProtectionProvider)
        {
            _dataProtectionProvider = dataProtectionProvider;
        }

        public string HashGenerate(string Input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {

                byte[] InputBytes = Encoding.UTF8.GetBytes(Input);

                // SHA256 kullanarak hashle
                byte[] InputHash = sha256.ComputeHash(InputBytes);

                return Convert.ToBase64String(InputHash);
            }
        }

        public string RandomHashGenerate()
        {
            using var random = RandomNumberGenerator.Create();
            var byteArray = new byte[32];
            random.GetBytes(byteArray);
            return Convert.ToBase64String(byteArray);
        }
    }
}
