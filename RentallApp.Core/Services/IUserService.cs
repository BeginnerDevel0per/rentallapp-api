using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Services
{
    public interface IUserService : IGenericService<User>
    {
        Task<UserInfoDto> GetUserInfo();

        Task UpdateInfo(UpdateProfileDto updateProfileDto);

        Task UpdateEmail(UpdateEmailDto updateEmailDto);

        Task UpdatePhoneNumber(UpdatePhoneNumberDto updatePhoneNumberDto);
        Task UpdatePassword(UpdatePasswordDto updatePasswordDto);

    }
}
