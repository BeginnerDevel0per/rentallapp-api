using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Helpers;
using RentallApp.Core.Services;
using RentallApp.Entity.Entites;
using RentallApp.Service.Exceptions;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Helpers
{
    public class GetInformationFromToken : IGetInformationFromToken
    {
        private readonly IHttpContextAccessor _contextAccessor;
     
        public GetInformationFromToken(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }
        public Guid GetUserId()
        {
            //tokendaki kullanıcı adı ve kullanıcı id bilgilerini çekiyorum. 
            var token = _contextAccessor?.HttpContext?.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(token))
            {
                if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    token = token.Substring("Bearer ".Length);
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jsonToken = tokenHandler.ReadJwtToken(token);
                    // Eğer kullanıcı kimliği bir claim olarak token içinde mevcutsa
                    var userIdClaim = jsonToken?.Claims.FirstOrDefault(c => c.Type == "UserId");
                    var UserName = jsonToken?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email);
                    if (userIdClaim != null && UserName != null)
                    {
                        return
                          Guid.Parse(userIdClaim.Value);
                    }
                    //Eğer kullanıcı kimliği claim'i bulunamazsa, hata fırlatıyoruz.
                    throw new InvalidOperationException("Token değerinde UserId ve Email claimi bulunamadı.");
                }
            }
            throw new ClientSideException("Token Bulunamadı.");

        }
    }
}
