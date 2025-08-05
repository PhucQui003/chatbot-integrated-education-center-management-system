using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Constants.ErrorConstant;
using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ModelHelper.CenterFilterCriteria;
using LuanVanTotNghiep.Data.ViewModels.CenterViewModels;
using LuanVanTotNghiep.DTO;
using Microsoft.Extensions.Configuration;
using PagedList.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Services
{
    public class CenterService : ICenterService
    {
        protected IUnitOfWork _unitOfWork;
        public CenterService(IUnitOfWork _IUnitOfWork, IConfiguration _config)
        {
            this._unitOfWork = _IUnitOfWork;
        }

        public async Task<ListViewModel> All()
        {
            IEnumerable<Center> allCenters = await this._unitOfWork.CenterRepository.GenericRepository.GetAsync(
                null,
                x => x.OrderByDescending(x => x.CreatedAt),
                x => x.UsersNavigation,
                x => x.CoursesNavigation,
                x => x.ClassesNavigation,
                x => x.TeachersNavigation,
                x => x.StudentsNavigation);
            ListViewModel data = new()
            {
                Activate = allCenters.Where(x => x.DeletedAt == null).ToList(),
                Deleted = allCenters.Where(x => x.DeletedAt != null).ToList()
            };

            return data;
        }

        public async Task Create(Center model)
        {
            await this._unitOfWork.CenterRepository.GenericRepository.AddAsync(model);
            await this._unitOfWork.SaveChangesAsync();
        }

        public ICollection<Center> Filter(CenterFilterCriteria data)
        {
            var deletedFilterResult = this._unitOfWork.CenterRepository.Filter(data);
            return deletedFilterResult.ToList();
        }

        public async Task<Center> Find(int id)
        {
            return await this._unitOfWork.CenterRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == id);
        }

        public async Task<List<Course>> GetCourses(int centerID)
        {
            var allCourse = await this._unitOfWork.CourseRepository.GenericRepository.GetAsync(x => x.CenterID == centerID);
            return allCourse.ToList();
        }

        public async Task<List<Class>> GetClasses(int centerID)
        {
            var allStudents = await this._unitOfWork.ClassRepository.GenericRepository.GetAsync(x => x.CenterID == centerID, x => x.OrderByDescending(x => x.CreatedAt));
            return allStudents.ToList();
        }

        public async Task SoftDelete(int id)
        {
            Center center = await this._unitOfWork.CenterRepository.GenericRepository.SingleOrDefaultAsync(x => x.ID == id);
            if(center != null)
            {
                center.DeletedAt = DateTime.Now;
                await this._unitOfWork.SaveChangesAsync();
            }
            else
            {
                throw new Exception(ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.CenterNotFound]);
            }
        }

        public void Update(Center model)
        {
            this._unitOfWork.CenterRepository.GenericRepository.Update(model);
            this._unitOfWork.SaveChangesAsync();
        }

        public async Task<ListViewModel> All(int centerID)
        {
            IEnumerable<Center> allCenters = await this._unitOfWork.CenterRepository.GenericRepository.GetAsync(
                x => x.ID == centerID,
                x => x.OrderByDescending(x => x.CreatedAt),
                x => x.UsersNavigation,
                x => x.CoursesNavigation,
                x => x.ClassesNavigation,
                x => x.TeachersNavigation,
                x => x.StudentsNavigation);
            ListViewModel data = new()
            {
                Activate = allCenters.Where(x => x.DeletedAt == null).ToList(),
                Deleted = allCenters.Where(x => x.DeletedAt != null).ToList()
            };

            return data;
        }

        public async Task<string> GetName(int centerID)
        {
            Center center = await this.Find(centerID);
            return center.Name;
        }
    }
}
