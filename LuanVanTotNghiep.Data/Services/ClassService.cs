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
    public class ClassService : IClassService
    {
        private IUnitOfWork _unitOfWork;
        public ClassService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task AddStudents(int classID, List<string> studentIDs)
        {
            Class chosenClass = await this._unitOfWork.ClassRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == classID, x => x.Students);
            foreach (var item in studentIDs)
            {
                if (!int.TryParse(item, out int result))
                {
                    continue;
                }
                Student student = await this._unitOfWork.StudentRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == Convert.ToInt32(item));
                chosenClass.Students.Add(student);
            }
            await this._unitOfWork.SaveChangesAsync();
        }

        public async Task<List<Class>> GetAll()
        {
            var allClasses = await this._unitOfWork.ClassRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt), x => x.Teacher, x => x.Students);
            return allClasses.ToList();
        }

        public async Task<List<Student>> StudentHaveNoClass(int classID)
        {
            var allStudent = await this._unitOfWork.StudentRepository.GenericRepository.GetAsync(null, x => x.OrderByDescending(x => x.CreatedAt), x => x.Center);
            var currentClass = await this._unitOfWork.ClassRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == classID, x => x.Students);
            return allStudent.Except(currentClass.Students).ToList();
        }

        public async Task<List<Student>> GetStudents(int classID)
        {
            Class currentClass = await this._unitOfWork.ClassRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == classID, x => x.Students);
            if (currentClass != null)
            {
                return currentClass.Students.ToList();
            }
            else
            {
                return new List<Student>();
            }
        }

        public async Task Remove(int id)
        {
            Class currentClass = await this._unitOfWork.ClassRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == id);
            currentClass.DeletedAt = DateTime.Now;
            await this._unitOfWork.SaveChangesAsync();
        }

        public async Task<string> GetClassName(int classID)
        {
            Class currentClass = await this._unitOfWork.ClassRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == classID);
            if (currentClass != null)
            {
                return currentClass.Name;
            }
            return null;
        }

        public async Task Create(Class model)
        {
            await this._unitOfWork.ClassRepository.GenericRepository.AddAsync(model);
            await this._unitOfWork.SaveChangesAsync();
        }

        public async Task<List<Class>> GetAll(int centerID)
        {
            var allClasses = await this._unitOfWork.ClassRepository.GenericRepository.GetAsync(x => x.DeletedAt == null && x.CenterID == centerID, x => x.OrderByDescending(x => x.CreatedAt), x => x.Teacher, x => x.Students);
            return allClasses.ToList();
        }

        public async Task<Class> Get(int id)
        {
            return await this._unitOfWork.ClassRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == id && x.DeletedAt == null, x => x.Teacher, x => x.Center, x => x.Course, x => x.Students);
        }
    }
}
