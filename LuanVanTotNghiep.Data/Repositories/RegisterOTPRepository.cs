using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class RegisterOTPRepository : IRegisterOTPRepository
    {
        protected LuanVanTotNghiepDbContext db;
        private GenericRepository<RegisterOTP> _genericRepository;
        public RegisterOTPRepository(LuanVanTotNghiepDbContext _db)
        {
            this.db = _db;
        }

        public GenericRepository<RegisterOTP> GenericRepository 
        {
            get
            {
                if(this._genericRepository == null)
                {
                    this._genericRepository = new GenericRepository<RegisterOTP>(this.db);
                }
                return this._genericRepository;
            }
        }
    }
}
