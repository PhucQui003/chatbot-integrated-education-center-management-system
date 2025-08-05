using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ViewModels.Home;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Services
{
    public class DetailCourseService : IDetailCourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        public DetailCourseService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<List<DetailCourse>> Get(int courseID)
        {
            var allDetailCourse = await this._unitOfWork
                .DetailCourseRepository
                .GenericRepository
                .GetAsync(x => x.DeletedAt == null 
                    && x.CourseID == courseID
                        , x => x.OrderByDescending(x => x.CreatedAt));
            return allDetailCourse.ToList();
        }

        public async Task<List<DetailCourse>> GetAll()
        {
            var allDetailCourse = await _unitOfWork
                .DetailCourseRepository
                .GenericRepository
                .GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt)
                    , x => x.Course);
            return allDetailCourse.ToList();
        }
    }
}
