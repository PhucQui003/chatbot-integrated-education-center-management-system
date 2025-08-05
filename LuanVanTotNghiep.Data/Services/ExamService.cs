using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ViewModels.Exam;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Services
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ExamService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<List<Examination>> All(int? centerID)
        {
            IEnumerable<Examination> all;
            if (centerID == null)
            {
                all = await this._unitOfWork.ExamRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt), x => x.Course, x => x.Center);
            }
            else
            {
                all = await this._unitOfWork.ExamRepository.GenericRepository.GetAsync(x => x.DeletedAt == null && x.CenterID == centerID, x => x.OrderByDescending(x => x.CreatedAt), x => x.Course, x => x.Center);
            }
            return all.ToList();
        }

        public async Task Create(string name, int centerID, int courseID, DateTime startDate, DateTime endDate)
        {
            Examination exam = new()
            {
                ExamName = name,
                CenterID = centerID,
                CourseID = courseID,
                StartDate = startDate,
                EndDate = endDate
            };
            await this._unitOfWork.ExamRepository.GenericRepository.AddAsync(exam);
            await this._unitOfWork.SaveChangesAsync();
        }

        public async Task<Examination> GetExam(int examID)
        {
            return await this._unitOfWork.ExamRepository.Get(examID);
        }

        public async Task<Subject> GetSubject(int examID)
        {
            var data = await this._unitOfWork.ExamRepository.GenericRepository.SingleOrDefaultAsync(x => x.DeletedAt == null && x.ID == examID, x => x.Center);
            if(data != null)
            {
                return data.Center.Subject;
            }
            throw new Exception("No found subject of center");
        }

        public async Task<AddExamViewModel> GetInforForAddExam()
        {
            var allTeachers = await this._unitOfWork.TeacherRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt), x => x.Center);
            var allClasses = await this._unitOfWork.ClassRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt), x => x.Students);
            var allCenters = await this._unitOfWork.CenterRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt));
            AddExamViewModel model = new()
            {
                AllTeachers = allTeachers.ToList(),
                Classes = allClasses.ToList(),
                Centers = allCenters.ToList()
            };
            return model;
        }
    }
}
