using LuanVanTotNghiep.Data.ViewModels.Exam;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface IExamService
    {
        Task<AddExamViewModel> GetInforForAddExam();
        Task Create(string name, int centerID, int courseID, DateTime startDate, DateTime endDate);
        Task<List<Examination>> All(int? centerID);
        Task<Examination> GetExam(int examID);
        Task<Subject> GetSubject(int examID);
    }
}
