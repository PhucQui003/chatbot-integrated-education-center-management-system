using LuanVanTotNghiep.Data.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.IUnitOfWork
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        IRegisterOTPRepository RegisterOTPRepository { get; }
        ICenterRepository CenterRepository { get; }
        IStudentRepository StudentRepository { get; }
        IClassRepository ClassRepository { get; }
        ICourseRepository CourseRepository { get; }
        ITeacherRepository TeacherRepository { get; }
        IExamRepository ExamRepository { get; }
        IDetailCourseRepository DetailCourseRepository { get; }
        Task SaveChangesAsync();
    }
}
