using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentallApp.Core.Services;
using RentallApp.Service.Services;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.UserDtos;

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("Info")]
        public async Task<IActionResult> GetUserInfo()
        {
            return Ok(CustomResponseDto<UserInfoDto>.SuccessResponse(await _userService.GetUserInfo()));
        }

        [HttpPut("Profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto updateProfileDto)
        {
            await _userService.UpdateInfo(updateProfileDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }


        [HttpPut("Email")]
        public async Task<IActionResult> UpdateEmail(UpdateEmailDto updateEmailDto)
        {

            await _userService.UpdateEmail(updateEmailDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }
        [HttpPut("PhoneNumber")]
        public async Task<IActionResult> UpdatePhoneNumber(UpdatePhoneNumberDto updatePhoneNumberDto)
        {
            await _userService.UpdatePhoneNumber(updatePhoneNumberDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }

        [HttpPut("Password")]
        public async Task<IActionResult> UpdatePassword(UpdatePasswordDto updatePasswordDto)
        {
            await Task.Delay(5000);
            await _userService.UpdatePassword(updatePasswordDto);
            return Ok(CustomResponseDto.SuccessResponse());
        }
    }
}
