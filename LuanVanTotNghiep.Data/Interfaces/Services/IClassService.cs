using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface IClassService
    {
        Task<List<Class>> GetAll();
        Task<List<Class>> GetAll(int centerID);
        Task<List<Student>> StudentHaveNoClass(int classID);
        Task AddStudents(int classID, List<string> studentIDs);
        Task<List<Student>> GetStudents(int classID);
        Task Remove(int id);
        Task<string> GetClassName(int classID);
        Task Create(Class model);
        Task<Class> Get(int id);
    }
}
