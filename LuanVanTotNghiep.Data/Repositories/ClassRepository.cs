using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private LuanVanTotNghiepDbContext db;
        private GenericRepository<Class> _genericRepository;

        public ClassRepository(LuanVanTotNghiepDbContext _db)
        {
            this.db = _db;
        }
        public GenericRepository<Class> GenericRepository
        {
            get
            {
                if(this._genericRepository == null)
                {
                    this._genericRepository = new GenericRepository<Class>(this.db);
                }
                return this._genericRepository;
            }
        }
    }
}
