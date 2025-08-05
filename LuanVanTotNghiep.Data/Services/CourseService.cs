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
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CourseService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }
 
        public async Task<List<Course>> Get(int centerID)
        {
            var allCourse = await this._unitOfWork.CourseRepository
                .GenericRepository
                .GetAsync(x => x.DeletedAt == null 
                    && x.CenterID == centerID
                    , x => x.OrderByDescending(x => x.CreatedAt)
                    , x => x.Center
                    , x => x.SysLevel);

            return allCourse.ToList();
        }

        public async Task<List<Course>> GetAll()
        {
            var allCourse = await _unitOfWork.CourseRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt), x => x.ClassesNavigation, x => x.Center, x => x.DetailCourses);
            return allCourse.ToList();
        }

        public async Task<List<Class>> GetClasses(int courseID)
        {
            var allClasses = await this._unitOfWork.CourseRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == courseID, x => x.ClassesNavigation);
            return allClasses.ClassesNavigation.ToList();
        }

        public async Task<StudentHomeViewModel> StudentHome(int centerID)
        {
            StudentHomeViewModel model = new()
            {
                CenterCourse = await this._unitOfWork
                    .CourseRepository
                    .GenericRepository
                    .GetAsync(x => x.DeletedAt == null 
                        && x.CenterID == centerID
                            , x => x.OrderByDescending(x => x.CreatedAt)
                            , x => x.ClassesNavigation, x => x.DetailCourses, _ => _.Center),
                SystemCourse = await this._unitOfWork.CourseRepository
                    .GenericRepository
                    .GetAsync(x => x.DeletedAt == null 
                        && x.CenterID != centerID
                        , x => x.OrderByDescending(x => x.CreatedAt)
                        , x => x.ClassesNavigation, x => x.DetailCourses, x => x.Center)
            };
            return model;
        }
    }
}
