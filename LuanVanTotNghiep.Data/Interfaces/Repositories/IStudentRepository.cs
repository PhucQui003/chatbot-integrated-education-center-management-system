using LuanVanTotNghiep.Data.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Repositories
{
    public interface IStudentRepository
    {
        GenericRepository<Student> GenericRepository { get; }
        Task<List<Student>> StudentNoInExam(int examID);
    }
}
