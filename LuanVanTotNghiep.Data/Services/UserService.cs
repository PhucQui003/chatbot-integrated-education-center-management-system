using LuanVanTotNghiep.Data.Constants.ErrorConstant;
using LuanVanTotNghiep.Data.Helper.EmailHelper;
using LuanVanTotNghiep.Data.Helper.JwtHelper;
using LuanVanTotNghiep.Data.Helper.PasswordHelper;
using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ModelHelper.HashResult;
using LuanVanTotNghiep.Data.ViewModels.UserViewModels;
using LuanVanTotNghiep.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Services
{
    public class UserService : IUserService
    {
        protected IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        public UserService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            this._unitOfWork = unitOfWork;
            this._configuration = config;
        }

        public async Task<IEnumerable<User>> Get(Expression<Func<User, bool>> condition = null, Func<IQueryable<User>, IOrderedQueryable<User>> orderBy = null, params Expression<Func<User, object>>[] includes)
        {
            return await this._unitOfWork.UserRepository.GenericRepository.GetAsync(condition, orderBy, includes);
        }

        public async Task Register(RegisterViewModel registerModel)
        {
            if (String.IsNullOrEmpty(registerModel.Name))
            {
                throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.NameIsNull]);
            }
            if (String.IsNullOrEmpty(registerModel.Email))
            {
                throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.EmailIsNull]);
            }
            if (String.IsNullOrEmpty(registerModel.Password))
            {
                throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.PasswordIsNull]);
            }
            if (await this._unitOfWork.UserRepository.GenericRepository.AnyAsync(x => x.Email == registerModel.Email))
            {
                throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.EmailIsExist]);
            }
            HashResult hashedResult = PasswordHelper.HashHMACSHA512(registerModel.Password);
            User newUser = new()
            {
                Name = registerModel.Name,
                Email = registerModel.Email,
                PasswordHash = hashedResult.Value,
                PasswordSalt = hashedResult.Key,
                SysRoleID = 4, // Student
                CenterID = 1,
                CreatedAt = DateTime.Now
            };
            await this._unitOfWork.UserRepository.GenericRepository.AddAsync(newUser);
            await this._unitOfWork.SaveChangesAsync();
        }

        public async Task SendMailForNewUser(string email)
        {
            var registerEmailSection = _configuration.GetSection("RegisterEmail");
            // get all email config from appsettings.json
            string rootEmail = registerEmailSection.GetSection("Email").Value;
            string username = registerEmailSection.GetSection("Username").Value;
            string password = registerEmailSection.GetSection("Password").Value;
            string smtpServer = registerEmailSection.GetSection("SmtpServer").Value;
            int smtpPort = Convert.ToInt32(registerEmailSection.GetSection("SmtpPort").Value);

            string new6digitOTP = PasswordHelper.CreateDigitOTP(6);

            RegisterOTP newOTPCode = new()
            {
                Email = email,
                OTP = new6digitOTP,
                IsActive = true
            };

            await this._unitOfWork.RegisterOTPRepository.GenericRepository.AddAsync(newOTPCode);
            await this._unitOfWork.SaveChangesAsync();

            string mailSubject = $"Xác thực email đăng kí tài khoản";
            string mailBody = $"Mã xác thực của bạn là: {new6digitOTP}";

            bool isSendingSuccess = EmailHelper.EmailSendingHandle(smtpServer, smtpPort, username, password, rootEmail, email, mailSubject, mailBody);
            
            if (!isSendingSuccess)
            {
                throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.SendMailFail]);
            }
        }

        public async Task<bool> RegisterOTPAuthentication(string email, string otpCode)
        {
            var currentOTPCode = await this._unitOfWork.RegisterOTPRepository.GenericRepository.SingleOrDefaultAsync(x => x.Email == email && x.OTP == otpCode && x.IsActive == true);
            if (currentOTPCode != null)
            {
                // if code is correct, update isActive to false
                currentOTPCode.IsActive = false;
                await this._unitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.OTPNotValid]);
            }
        }

        public async Task ActivateUser(string email)
        {
            User currentUser = await this._unitOfWork.UserRepository.GenericRepository.SingleOrDefaultAsync(x => x.Email == email);
            if (!currentUser.IsActived)
            {
                currentUser.IsActived = true;
            }
            await this._unitOfWork.SaveChangesAsync();
        }

        public async Task<string> Verify(string email, string password)
        {
            // get login user with input email
            var user = await this._unitOfWork.UserRepository.GenericRepository.SingleOrDefaultAsync(x => x.Email == email, x => x.Role, x => x.Center);
            if (user != null)
            {
                if (user.IsBlocked)
                {
                    throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.AccountWasBlocked]);
                }

                var hashedLoginPassword = PasswordHelper.HashHMACSHA512WithKey(password, user.PasswordSalt);

                if (!hashedLoginPassword.SequenceEqual(user.PasswordHash))
                {
                    throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.PasswordFail]);
                }

                return (JwtHelper.General(user));
            }
            throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.EmailNotExist]);
        }

        public async Task<User> Get(int id)
        {
            return await this._unitOfWork.UserRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == id, x => x.Role, x => x.Center);
        }
    }
}

