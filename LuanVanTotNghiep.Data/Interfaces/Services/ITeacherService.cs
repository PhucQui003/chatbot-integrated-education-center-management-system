using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface ITeacherService
    {
        Task<List<Teacher>> GetAll();
        Task<List<Teacher>> GetInCenter(int centerID);
    }
}
