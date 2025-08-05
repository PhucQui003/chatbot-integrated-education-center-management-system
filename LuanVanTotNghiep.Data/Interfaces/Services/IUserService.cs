using LuanVanTotNghiep.Data.ViewModels.UserViewModels;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> Get(Expression<Func<User, bool>> condition = null, Func<IQueryable<User>, IOrderedQueryable<User>> orderBy = null, params Expression<Func<User, object>>[] includes);
        Task Register(RegisterViewModel registerModel);
        Task SendMailForNewUser(string email);
        Task<bool> RegisterOTPAuthentication(string email, string otpCode);
        Task ActivateUser(string email);
        Task<string> Verify(string email, string password);
        Task<User> Get(int id);
    }
}
