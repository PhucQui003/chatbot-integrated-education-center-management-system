using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Constants.ErrorConstant
{
    public static class ErrorConstant
    {
        public enum ErrorCode
        {
            // user
            NameIsNull,
            EmailIsNull,
            PasswordIsNull,
            SendMailFail,
            EmailIsExist,
            OTPNotValid,
            EmailOrOTPIsNull,
            EmailOrPasswordIsNull,
            EmailNotExist,
            PasswordFail,
            AccountWasBlocked,
            
            // center
            FilterIsNull,
            CenterNotFound,
        }

        public static Dictionary<Enum, string> ErrorMessage = new()
        {
            { ErrorCode.NameIsNull, "Tên không được để trống" },
            { ErrorCode.EmailIsNull, "Email không được để trống" },
            { ErrorCode.PasswordIsNull, "Password không được để trống" },
            { ErrorCode.SendMailFail, "Không gửi được mail, vui lòng thử lại sau ít phút" },
            { ErrorCode.EmailIsExist, "Email đã tồn tại" },
            { ErrorCode.OTPNotValid, "OTP không tồn tại hoặc đã được sử dụng, vui lòng kiểm tra lại"},
            { ErrorCode.EmailOrOTPIsNull, "Vui lòng kiểm tra lại mã OTP không được để trống"},
            { ErrorCode.EmailOrPasswordIsNull, "Email hoặc mật khẩu không được để trống"},
            { ErrorCode.EmailNotExist, "Tài khoản email này không tồn tại"},
            { ErrorCode.PasswordFail, "Sai mật khẩu"},
            { ErrorCode.AccountWasBlocked, "Tài khoản của bạn đã bị khóa"},
            { ErrorCode.FilterIsNull, "Filter không được để trống"},
            { ErrorCode.CenterNotFound, "Không tìm thấy trung tâm chỉ định"},
        };
    }
}
