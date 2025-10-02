using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Services
{
    public interface ISessionService : IGenericService<User>
    {
        Task<Token> RefreshAccessToken(string RefreshToken);

        Task<Token> Login(string Email, string Password);

        Task Register(RegisterDto RegisterDto);

        Task SendEmailVerificationCode(string Email);

        Task SendEmailForForgotPassword(string Email);

        Task<string> TokenValidationForForgotPassword(string Hash);
        Task ResetPassword(string Hash, string NewPassword);
        Task<Token> EmailVerification(string VerificationCode);
        Task Logout();

    }
}
