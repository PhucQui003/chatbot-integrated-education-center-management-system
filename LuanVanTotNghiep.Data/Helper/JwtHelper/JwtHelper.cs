using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.DTO;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Helper.JwtHelper
{
    public static class JwtHelper
    {
        public static string General(User user)
        {
            string isNull = AppConstant.DATA_IS_NULL;
            string defaultAvatarPath = "/assets/images/user.jpg";
            var symetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AppConstant.PRIVATE_KEY));
            var credentials = new SigningCredentials(symetricSecurityKey, SecurityAlgorithms.HmacSha256Signature);
            var header = new JwtHeader(credentials);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name ?? isNull),
                new Claim(AppClaimTypes.PhoneNumber, user.PhoneNumber ?? isNull),
                new Claim(AppClaimTypes.RoleName, user.Role != null ? user.Role.Name : isNull),
                new Claim(AppClaimTypes.AvatarPath, user.AvatarPath ?? defaultAvatarPath),
                new Claim(AppClaimTypes.CenterID, user.CenterID != null ? user.CenterID.ToString() : isNull),
                new Claim(AppClaimTypes.CenterName, user.Center != null ? user.Center.Name : "Admin hệ thống"),
                new Claim(AppClaimTypes.StudentID, user.StudentID != null ? user.StudentID.ToString() : "-1"),
                new Claim(ClaimTypes.Role, user.Role != null ? user.Role.Name.ToString() : isNull)
            };
            var token = new JwtSecurityToken(
            issuer: AppConstant.ISSUER,
            audience: AppConstant.ISSUER,
            claims,
            expires: DateTime.Now.AddMinutes(120),
            signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static string BuildToken(User user)
        {
            var claims = new[]
            {
                new Claim("ID", user.ID.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.Role, user.Role.Name.ToString()),
                new Claim(ClaimTypes.Name, user.Name)
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AppConstant.PRIVATE_KEY));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
            var tokenDescriptor = new JwtSecurityToken(
                AppConstant.ISSUER,
                AppConstant.ISSUER,
                claims,
                expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public static bool IsTokenValid(string token)
        {
            var mySecret = Encoding.UTF8.GetBytes(AppConstant.PRIVATE_KEY);
            var mySecurityKey = new SymmetricSecurityKey(mySecret);
            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                tokenHandler.ValidateToken(token,
                new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = AppConstant.ISSUER,
                    ValidAudience = AppConstant.ISSUER,
                    IssuerSigningKey = mySecurityKey,
                }, out SecurityToken validatedToken);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
    }
}
