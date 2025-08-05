using LuanVanTotNghiep.Data.ModelHelper.CenterFilterCriteria;
using LuanVanTotNghiep.Data.ViewModels.CenterViewModels;
using LuanVanTotNghiep.DTO;
using PagedList.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface ICenterService
    {
        Task<ListViewModel> All();
        Task<ListViewModel> All(int centerID);
        ICollection<Center> Filter(CenterFilterCriteria data);
        Task Create(Center model);
        Task<Center> Find(int id);
        void Update(Center model);
        Task SoftDelete(int id);
        Task<List<Course>> GetCourses(int centerID);
        Task<List<Class>> GetClasses(int centerID);
        Task<string> GetName(int centerID);
    }
}
