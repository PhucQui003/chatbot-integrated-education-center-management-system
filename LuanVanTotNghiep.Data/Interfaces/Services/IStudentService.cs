using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAll();
        Task<List<Student>> Get(int centerID);
        Task<Student> GetStudent(int accountID);
        Task<List<Student>> StudentNoInExam(int examID);
    }
}
