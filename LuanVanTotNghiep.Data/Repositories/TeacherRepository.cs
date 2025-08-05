using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private LuanVanTotNghiepDbContext db;
        private GenericRepository<Teacher> _genericRepository;

        public TeacherRepository(LuanVanTotNghiepDbContext _db)
        {
            this.db = _db;
        }
        public GenericRepository<Teacher> GenericRepository
        {
            get
            {
                if(this._genericRepository == null)
                {
                    this._genericRepository = new GenericRepository<Teacher>(this.db);
                }
                return this._genericRepository;
            }
        }
    }
}
