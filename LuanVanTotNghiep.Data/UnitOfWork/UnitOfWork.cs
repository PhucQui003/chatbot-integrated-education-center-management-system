using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        // toàn bộ app sẽ sử dụng duy nhất một dbContext này
        protected readonly LuanVanTotNghiepDbContext db = new LuanVanTotNghiepDbContext();
        protected IUserRepository _userRepository;
        protected IRegisterOTPRepository _registerOTPRepository;
        protected ICenterRepository _centerRepository;
        protected IStudentRepository _studentRepository;
        protected IClassRepository _classRepository;
        protected ICourseRepository _courseRepository;
        protected ITeacherRepository _teacherRepository;
        protected IExamRepository _examRepository;
        protected IDetailCourseRepository _detailCourseRepository;
        public IUserRepository UserRepository
        {
            get
            {
                if (this._userRepository == null)
                {
                    this._userRepository = new UserRepository(this.db);
                }
                return this._userRepository;
            }
        }

        public IRegisterOTPRepository RegisterOTPRepository
        {
            get
            {
                if(this._registerOTPRepository == null)
                {
                    this._registerOTPRepository = new RegisterOTPRepository(this.db);
                }
                return this._registerOTPRepository;
            }
        }

        public ICenterRepository CenterRepository
        {
            get
            {
                if(this._centerRepository == null)
                {
                    this._centerRepository = new CenterRepository(this.db);
                }
                return this._centerRepository;
            }
        }

        public IStudentRepository StudentRepository
        {
            get
            {
                if(this._studentRepository == null)
                {
                    this._studentRepository = new StudentRepository(this.db);
                }
                return this._studentRepository;
            }
        }

        public IClassRepository ClassRepository
        {
            get
            {
                if(this._classRepository == null)
                {
                    this._classRepository = new ClassRepository(this.db);
                }
                return this._classRepository;
            }
        }

        public ICourseRepository CourseRepository
        {
            get
            {
                if(this._courseRepository == null)
                {
                    this._courseRepository = new CourseRepository(this.db);
                }
                return this._courseRepository;
            }
        }

        public ITeacherRepository TeacherRepository
        {
            get
            {
                if(this._teacherRepository == null)
                {
                    this._teacherRepository = new TeacherRepository(this.db);
                }
                return this._teacherRepository;
            }
        }

        public IExamRepository ExamRepository
        {
            get
            {
                if(this._examRepository == null)
                {
                    this._examRepository = new ExamRepository(this.db);
                }
                return this._examRepository;
            }
        }

        public IDetailCourseRepository DetailCourseRepository
        {
            get
            {
                if (this._detailCourseRepository == null)
                {
                    this._detailCourseRepository = new DetailCourseRepository(this.db);
                }
                return this._detailCourseRepository;
            }
        }


        public async Task SaveChangesAsync()
        {
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }
}
