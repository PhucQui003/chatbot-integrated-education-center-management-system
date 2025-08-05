using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ViewModels.Home;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Services
{
    public class HomeService : IHomeService
    {
        private IUnitOfWork _unitOfWork;
        public HomeService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<HomeViewModel> Home(int? centerID)
        {
            HomeViewModel model = new()
            {
                SysCenterNumber = await this._unitOfWork.CenterRepository.GenericRepository.Count(x => x.DeletedAt == null),
                SysEmployeeNumber = await this._unitOfWork.UserRepository.GenericRepository.Count(x => x.DeletedAt == null),
                SysClassNumber = await this._unitOfWork.ClassRepository.GenericRepository.Count(x => x.DeletedAt == null),
                SysCourseNumber = await this._unitOfWork.CourseRepository.GenericRepository.Count(x => x.DeletedAt == null),
                SysExamNumber = await this._unitOfWork.ExamRepository.GenericRepository.Count(x => x.DeletedAt == null),
                SysStudentNumber = await this._unitOfWork.StudentRepository.GenericRepository.Count(x => x.DeletedAt == null),
                SysTeacherNumber = await this._unitOfWork.TeacherRepository.GenericRepository.Count(x => x.DeletedAt == null)
            };

            if (centerID != null)
            {
                model.CenClassNumber = await this._unitOfWork.ClassRepository.GenericRepository.Count(x => x.DeletedAt == null && x.CenterID == centerID);
                model.CenCourseNumber = await this._unitOfWork.CourseRepository.GenericRepository.Count(x => x.DeletedAt == null && x.CenterID == centerID);
                model.CenEmployeeNumber = await this._unitOfWork.UserRepository.GenericRepository.Count(x => x.DeletedAt == null && x.CenterID == centerID);
                model.CenStudentNumber = await this._unitOfWork.StudentRepository.GenericRepository.Count(x => x.DeletedAt == null && x.CenterID == centerID);
                model.CenExamNumber = await this._unitOfWork.ExamRepository.GenericRepository.Count(x => x.DeletedAt == null && x.CenterID == centerID);
                model.SysTeacherNumber = await this._unitOfWork.TeacherRepository.GenericRepository.Count(x => x.DeletedAt == null && x.CenterID == centerID);
            }
            return model;
        }
    }
}
