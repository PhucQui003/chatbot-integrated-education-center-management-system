using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        protected readonly LuanVanTotNghiepDbContext db;
        protected GenericRepository<User> _userGenericRepository;

        public UserRepository(LuanVanTotNghiepDbContext _db)
        {
            this.db = _db;
        }

        public GenericRepository<User> GenericRepository
        {
            get
            {
                if (this._userGenericRepository == null)
                {
                    this._userGenericRepository = new GenericRepository<User>(this.db);
                }
                return this._userGenericRepository;
            }
        }
    }
}
