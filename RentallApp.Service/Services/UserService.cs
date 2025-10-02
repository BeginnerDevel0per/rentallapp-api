using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RentallApp.Core.Helpers;
using RentallApp.Core.Repositories;
using RentallApp.Core.Securities;
using RentallApp.Core.Services;
using RentallApp.Core.UnitOfWork;
using RentallApp.Entity.Entites;
using RentallApp.Service.Exceptions;
using RentallApp.Service.Helpers;
using RentallApp.Shared.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Services
{
    public class UserService : GenericService<User>, IUserService
    {
        private readonly IGetInformationFromToken getInformationFromToken;
        private readonly IMapper _Mapper;
        private readonly IDataHash dataHash;
        public UserService(IGenericRepository<User> genericRepository, IUnitOfWork unitOfWork, IGetInformationFromToken getInformationFromToken, IMapper mapper, IDataHash dataHash) : base(genericRepository, unitOfWork)
        {
            this.getInformationFromToken = getInformationFromToken;
            _Mapper = mapper;
            this.dataHash = dataHash;
        }

        public async Task<UserInfoDto> GetUserInfo()
        {
            var userId = getInformationFromToken.GetUserId();
            var user = await _repository.Where(x => x.Id == userId).FirstOrDefaultAsync();
            if (user == null)
                throw new UnauthorizedAccessException("Token Bulunamadı.");
            return _Mapper.Map<UserInfoDto>(user);
        }

        public async Task UpdateEmail(UpdateEmailDto updateEmailDto)
        {
            var UserId = getInformationFromToken.GetUserId();

            var User = await _repository.Where(x => x.Id == UserId).FirstOrDefaultAsync();
            if (User == null)
                throw new ClientSideException("Kullanıcı bulunamadı.");
            if (updateEmailDto.Email != User.Email && await _repository.AnyAsync(x => x.Email == updateEmailDto.Email))
                throw new ClientSideException("Bu e-posta adresi zaten kullanılıyor.");



            User.Email = updateEmailDto.Email;

            _repository.Update(User);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateInfo(UpdateProfileDto updateProfileDto)
        {
            var UserId = getInformationFromToken.GetUserId();
            var User = await _repository.Where(x => x.Id == UserId).FirstOrDefaultAsync();
            if (User == null)
                throw new ClientSideException("Kullanıcı bulunamadı.");

            User.Name = updateProfileDto.Name;
            User.Surname = updateProfileDto.Surname;
            _repository.Update(User);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdatePassword(UpdatePasswordDto updatePasswordDto)
        {
            var UserId = getInformationFromToken.GetUserId();
            var User = await _repository.Where(x => x.Id == UserId).FirstOrDefaultAsync();
            if (User == null)
                throw new ClientSideException("Kullanıcı bulunamadı.");


            if (User.Password != dataHash.HashGenerate(updatePasswordDto.CurrentPassword))
                throw new ClientSideException("Şimdiki şifre hatalı.");

            User.Password = dataHash.HashGenerate(updatePasswordDto.NewPassword);
            User.LastPasswordUpdateDate = DateTime.Now;
            _repository.Update(User);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdatePhoneNumber(UpdatePhoneNumberDto updatePhoneNumberDto)
        {
            var UserId = getInformationFromToken.GetUserId();
            var User = await _repository.Where(x => x.Id == UserId).FirstOrDefaultAsync();
            if (User == null)
                throw new ClientSideException("Kullanıcı bulunamadı.");

            User.PhoneNumber = updatePhoneNumberDto.PhoneNumber;
            _repository.Update(User);
            await _unitOfWork.CommitAsync();
        }
    }
}
