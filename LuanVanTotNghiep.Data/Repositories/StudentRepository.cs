using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private GenericRepository<Student> _genericRepository;
        private readonly LuanVanTotNghiepDbContext db;

        public StudentRepository(LuanVanTotNghiepDbContext db)
        {
            this.db = db;
        }

        public GenericRepository<Student> GenericRepository
        {
            get
            {
                if(this._genericRepository == null)
                {
                    this._genericRepository = new GenericRepository<Student>(this.db);
                }
                return this._genericRepository;
            }
        }

        public async Task<List<Student>> StudentNoInExam(int examID)
        {
            var currentExam = db.ExaminationInformations
                .Where(x => x.ExaminationID == examID)
                .ToList();
            return null;
        }
    }
}
