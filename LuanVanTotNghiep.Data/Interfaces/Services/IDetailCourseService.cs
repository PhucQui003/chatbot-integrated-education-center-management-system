using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface IDetailCourseService
    {
        Task<List<DetailCourse>> Get(int courseID);
        Task<List<DetailCourse>> GetAll();
    }
}
