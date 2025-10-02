using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentallApp.Api.Filters;
using RentallApp.Core.Services;
using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.UserDtos;

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class SessionController : ControllerBase
    {
        private readonly ISessionService _SessionService;

        public SessionController(ISessionService sessionService)
        {
            _SessionService = sessionService;
        }

        [HttpGet("Login")]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            return Ok(CustomResponseDto<Token>.SuccessResponse(await _SessionService.Login(Email, Password)));
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto RegisterDto)
        {
            await _SessionService.Register(RegisterDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }

        [HttpGet("RefreshToken")]
        public async Task<IActionResult> GetNewToken([FromHeader] string RefreshToken)
        {
            return Ok(CustomResponseDto<Token>.SuccessResponse(await _SessionService.RefreshAccessToken(RefreshToken)));
        }


        [Authorize]
        [HttpGet("Logout")]
        public async Task<IActionResult> Logout()
        {
            await _SessionService.Logout();
            return Ok(CustomResponseDto.SuccessResponse());
        }


        [HttpGet("EmailVerification")]
        public async Task<IActionResult> EmailVerification(string verificationCode)
        {
            return Ok(CustomResponseDto<Token>.SuccessResponse(await _SessionService.EmailVerification(verificationCode)));
        }
        [HttpGet("SendEmailVerificationCode")]
        public async Task<IActionResult> SendEmailVerificationCode(string Email)
        {
            //e-posta doğrulaması 
            await _SessionService.SendEmailVerificationCode(Email);
            return Ok(CustomResponseDto.SuccessResponse());
        }


        [HttpGet("SendEmailForForgotPassword")]
        public async Task<IActionResult> SendEmailForForgotPassword(string Email)
        {
            //şifre değişimi
            await _SessionService.SendEmailForForgotPassword(Email);
            return Ok(CustomResponseDto.SuccessResponse());
        }

        [HttpGet("VerificationTokenForForgotPassword")]
        public async Task<IActionResult> VerificationTokenForForgotPassword(string Token)
        {
            return Ok(CustomResponseDto<string>.SuccessResponse(await _SessionService.TokenValidationForForgotPassword(Token)));
        }
        [HttpGet("ResetPassword")]
        public async Task<IActionResult> ResetPassword(string Token, string NewPassword)
        {
            await _SessionService.ResetPassword(Token, NewPassword);
            return Ok(CustomResponseDto.SuccessResponse());
        }
    }
}
