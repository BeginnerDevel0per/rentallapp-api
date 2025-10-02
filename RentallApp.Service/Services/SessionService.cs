using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using RentallApp.Core.Helpers;
using RentallApp.Core.Notification;
using RentallApp.Core.Repositories;
using RentallApp.Core.Securities;
using RentallApp.Core.Services;
using RentallApp.Core.UnitOfWork;
using RentallApp.Entity.Entites;
using RentallApp.Service.Exceptions;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Services
{
    public class SessionService : GenericService<User>, ISessionService
    {

        private readonly IGetInformationFromToken _GetInformationFromToken;

        private readonly IGetToken _GetToken;

        private readonly IDataHash _DataHash;

        private readonly IEmailNotification _EmailNotification;
        private readonly IHostEnvironment _Environment;
        private readonly IEmailService _EmailService;
        private readonly IGenericRepository<PasswordReset> _PasswordResetService;
        private readonly IConfiguration _Configuration;
        private readonly IMapper _Mapper;
        public SessionService(IGenericRepository<User> genericRepository, IUnitOfWork unitOfWork, IGetInformationFromToken getInformationFromToken, IGetToken getToken, IDataHash dataHash, IEmailNotification emailNotification, IEmailService emailService, IHostEnvironment environment, IGenericRepository<PasswordReset> passwordResetService, IConfiguration configuration, IMapper mapper) : base(genericRepository, unitOfWork)
        {
            _GetInformationFromToken = getInformationFromToken;
            _GetToken = getToken;
            _DataHash = dataHash;
            _EmailNotification = emailNotification;
            _EmailService = emailService;
            _Environment = environment;
            _PasswordResetService = passwordResetService;
            _Configuration = configuration;
            _Mapper = mapper;
        }


        public async Task<Token> Login(string Email, string Password)
        {
            var Customer = await _repository.Where(x => x.Email == Email && x.Password == Password).FirstOrDefaultAsync();
            //if (Customer != null && Customer.EmailValidation == false)
            //{
            //    throw new ForbiddenException("E-posta adresini doğrulamanız gerekiyor.");
            //}

            if (Customer != null)
            {
                var token = _GetToken.CreateToken(Customer.Id,Customer.Name,Customer.Surname, Customer.Email, "Customer", Customer.LastPasswordUpdateDate);
                Customer.RefreshToken = _DataHash.HashGenerate(token.RefreshToken);
                Customer.RefreshTokenExpiryTime = DateTime.Now.AddDays(15);
                _repository.Update(Customer);
                await _unitOfWork.CommitAsync();
                return token;
            }
            throw new ClientSideException("Kullanıcı adı veya şifre hatalı.");
        }

        public async Task Logout()
        {
            //If you log out from here, the refresh token is invalidated.
            var UserId = _GetInformationFromToken.GetUserId();
            var User = await _repository.Where(x => x.Id == UserId).FirstOrDefaultAsync();
            if (User != null)
                throw new ClientSideException("Kullanıcı bulunamadı.");
            User.RefreshToken = null;
            User.RefreshTokenExpiryTime = null;
            _repository.Update(User);
            await _unitOfWork.CommitAsync();
            throw new ClientSideException("Geçersiz token.");
        }

        public async Task<Token> RefreshAccessToken(string RefreshToken)
        {
            var yakala = _DataHash.HashGenerate(RefreshToken);
            var Customer = await _repository.Where(x => x.RefreshToken == _DataHash.HashGenerate(RefreshToken)).FirstOrDefaultAsync();
            if (Customer != null && Customer.RefreshTokenExpiryTime > DateTime.Now)
            {
                return _GetToken.CreateToken(Customer.Id,Customer.Name ,Customer.Surname,Customer.Email, "Customer", Customer.LastPasswordUpdateDate);
            }
            throw new ClientSideException("Geçersiz token.");
        }




        public async Task Register(RegisterDto registerDto)
        {
            var isEmailUsage = await _repository.Where(x => x.Email == registerDto.Email).FirstOrDefaultAsync();
            if (isEmailUsage != null)
                throw new ClientSideException("Bu E-posta adresi zaten kullanılıyor.");

            var user = _Mapper.Map<User>(registerDto);
            user.Password = registerDto.Password;
            await _repository.AddAsync(user);
            await _unitOfWork.CommitAsync();
        }

        public async Task ResetPassword(string Hash, string NewPassword)
        {
            var PasswordResetAndUser = await _PasswordResetService.Where(x => x.Token == Hash && x.Used == false).Include(x => x.User).FirstOrDefaultAsync();

            if (PasswordResetAndUser == null || PasswordResetAndUser.ExpiresAt <= DateTime.Now)
                throw new ClientSideException("Bağlantı geçersiz veya süresi dolmuş.");

            PasswordResetAndUser.User.Password = _DataHash.HashGenerate(NewPassword);
            PasswordResetAndUser.Used = true;

            _PasswordResetService.Update(PasswordResetAndUser);
            await _unitOfWork.CommitAsync();
        }

        public async Task SendEmailForForgotPassword(string Email)
        {
            var user = await _repository.Where(x => x.Email == Email).FirstOrDefaultAsync();

            if (user == null)
                throw new ClientSideException("Bu e-postaya ait hesap bulunamadı.");


            string filePath = Path.Combine(_Environment.ContentRootPath, "wwwroot", "EmailTemplate", "ForgotPasswordTemplate.html");
            var htmlTemplate = await File.ReadAllTextAsync(filePath);
            var Hash = _DataHash.RandomHashGenerate();
            await _EmailNotification.SendEmailAsync(user.Email, "Şifre Sıfırlama", htmlTemplate.Replace("{ResetPasswordAddress}", $"{_Configuration["Client:BaseUrl"]}/reset-password/{Hash}"));

            PasswordReset passwordReset = new()
            {
                Token = Hash,
                ExpiresAt = DateTime.Now.AddHours(1),
                Used = false,
                UserId = user.Id,
            };
            await _PasswordResetService.AddAsync(passwordReset);
            await _unitOfWork.CommitAsync();
        }

        public async Task<Token> EmailVerification(string VerificationCode)
        {
            //Geçerli doğrulama kodu varmı kontrol ediliyor
            var EmailVerification = await _EmailService
                .Where(x => x.VerificationCode == VerificationCode && x.IsVerified == false && x.ExpiresAt >= DateTime.Now && x.IsValid == true)
                .Include(x => x.User)
                .FirstOrDefaultAsync();
            if (EmailVerification == null)
                throw new ClientSideException("Doğrulama kodunu hatalı girdiniz.");



            //burada eğer kod doğrulanırsa kullanıcının emaili doğrulanacak ve token verilip frontendde anasayfaya yönlendirilecek.
            EmailVerification.IsVerified = true;//kod doğrulanıyor
            EmailVerification.IsValid = false;//geçersiz kılınıyor 
            EmailVerification.User.EmailValidation = true;


            //token veriliyor.
            var token = _GetToken.CreateToken(EmailVerification.User.Id,EmailVerification.User.Name,
               EmailVerification.User.Surname , EmailVerification.User.Email, "Customer", EmailVerification.User.LastPasswordUpdateDate);
            EmailVerification.User.RefreshToken = _DataHash.HashGenerate(token.RefreshToken);
            EmailVerification.User.RefreshTokenExpiryTime = DateTime.Now.AddDays(15);


            await _EmailService.UpdateAsync(EmailVerification);
            await _unitOfWork.CommitAsync();
            return token;
        }
        public async Task SendEmailVerificationCode(string Email)
        {
            var User = await _repository.Where(x => x.Email == Email).FirstOrDefaultAsync() ?? throw new ClientSideException("Geçersiz E-posta adresi.");


            if (User.EmailValidation)
                throw new ClientSideException("E-posta zaten doğrulandı.");
            //Geçerli doğrulama kodu varmı kontrol ediliyor
            var IsEmailVerifications = await _EmailService
                .Where(x => x.IsVerified == false && x.ExpiresAt >= DateTime.Now && x.User.Email == Email && x.IsValid == true)
                .FirstOrDefaultAsync();
            if (IsEmailVerifications != null)
                //eğer hali hazırda geçerli bir kodu varken tekrar kod isterse eski kod geçersiz kılınıyor.
                IsEmailVerifications.IsValid = false;



            Random random = new();
            var verificationCode = random.Next(100000, 999999);
            EmailVerification emailVerification = new()
            {
                User = User,
                VerificationCode = verificationCode.ToString(),
                IsVerified = false,
                IsValid = true,
                SentEmail = Email,
            };
            emailVerification.ExpiresAt = emailVerification.CreateDate.AddMinutes(30);


            string filePath = Path.Combine(_Environment.ContentRootPath, "wwwroot", "EmailTemplate", "EmailVerificationTemplate.html");

            //burada template okunmalı
            var htmlTemplate = await File.ReadAllTextAsync(filePath);

            await _EmailNotification.SendEmailAsync(User.Email, "E-posta Doğrulama", htmlTemplate.Replace("{VerificationCode}", verificationCode.ToString()));
            await _EmailService.AddAsync(emailVerification);
            await _unitOfWork.CommitAsync();
        }

        public async Task<string> TokenValidationForForgotPassword(string Hash)
        {
            var PasswordResetAndCustomer = await _PasswordResetService.Where(x => x.Token == Hash && x.Used == false).Include(x => x.User).FirstOrDefaultAsync();
            if (PasswordResetAndCustomer == null || PasswordResetAndCustomer.ExpiresAt <= DateTime.Now)
                throw new ClientSideException("Bağlantı geçersiz veya süresi dolmuş.");

            return PasswordResetAndCustomer.User.Email;
        }
    }
}
