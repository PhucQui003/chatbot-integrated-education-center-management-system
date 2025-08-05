using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<List<Student>> Get(int centerID)
        {
            var students = await this._unitOfWork.StudentRepository.GenericRepository.GetAsync(x => x.DeletedAt == null && x.CenterID == centerID, x => x.OrderBy(x => x.CreatedAt), x => x.Classes);
            return students.ToList();
        }

        public async Task<List<Student>> GetAll()
        {
            var students = await this._unitOfWork.StudentRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderBy(x => x.CreatedAt), x => x.Classes);
            return students.ToList();
        }

        public async Task<Student> GetStudent(int accountID)
        {
            // db.Students.Select(x => new StudentViewModel { Email = x.Email,  x.FullName}).Where(x => x.Code == "123").SingleOrDefault();
            return await this._unitOfWork.StudentRepository
                .GenericRepository
                .SingleOrDefaultAsync(x => x.DeletedAt == null && x.AccountID == accountID);
        }

        public async Task<List<Student>> StudentNoInExam(int examID)
        {
            var allStudent = await this._unitOfWork.StudentRepository.GenericRepository.GetAsync(null);
            return allStudent.ToList();
        }
    }
}
