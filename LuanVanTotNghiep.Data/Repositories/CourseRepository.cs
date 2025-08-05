using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        protected LuanVanTotNghiepDbContext db;
        protected GenericRepository<Course> _genericRepository;
        public CourseRepository(LuanVanTotNghiepDbContext db)
        {
            this.db = db;
        }

        public GenericRepository<Course> GenericRepository
        {
            get
            {
                if(this._genericRepository == null)
                {
                    this._genericRepository = new GenericRepository<Course>(this.db);
                }
                return this._genericRepository;
            }
        }
    }
}
