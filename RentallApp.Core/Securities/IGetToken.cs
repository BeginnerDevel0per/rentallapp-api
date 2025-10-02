using RentallApp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Securities
{
    public interface IGetToken
    {
        Token CreateToken(Guid UserId,string Name,string Surname, string EmailAddress, string Roll, DateTime? LastUpdatePasswordDate);
        string CreateRefreshToken();
    }
}
