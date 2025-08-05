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
    public class TeacherService : ITeacherService
    {
        protected IUnitOfWork _unitOfWork;
        public TeacherService(IUnitOfWork _IUnitOfWork)
        {
            this._unitOfWork = _IUnitOfWork;
        }
        public async Task<List<Teacher>> GetAll()
        {
            var allTeachers = await this._unitOfWork.TeacherRepository.GenericRepository.GetAsync(x => x.DeletedAt == null, x => x.OrderByDescending(x => x.CreatedAt));
            return allTeachers.ToList();
        }

        public async Task<List<Teacher>> GetInCenter(int centerID)
        {
            var allTeacher = await this._unitOfWork.TeacherRepository.GenericRepository.GetAsync(x => x.DeletedAt == null && x.CenterID == centerID, x => x.OrderByDescending(x => x.CreatedAt));
            return allTeacher.ToList();
        }
    }
}
