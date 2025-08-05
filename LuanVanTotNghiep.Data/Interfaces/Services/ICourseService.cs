using LuanVanTotNghiep.Data.ViewModels.Home;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface ICourseService
    {
        Task<List<Course>> GetAll();
        Task<List<Class>> GetClasses(int courseID);
        Task<List<Course>> Get(int centerID);
        Task<StudentHomeViewModel> StudentHome(int centerID);
    }
}
