using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class DetailCourseRepository : IDetailCourseRepository
    {
        protected LuanVanTotNghiepDbContext db;
        protected GenericRepository<DetailCourse> _genericRepository;
        public DetailCourseRepository(LuanVanTotNghiepDbContext db)
        {
            this.db = db;
        }

        public GenericRepository<DetailCourse> GenericRepository
        {
            get
            {
                if (this._genericRepository == null)
                {
                    this._genericRepository = new GenericRepository<DetailCourse>(this.db);
                }
                return this._genericRepository;
            }
        }
    }
}
