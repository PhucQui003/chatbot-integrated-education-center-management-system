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
    public class ExamRepository : IExamRepository
    {
        protected LuanVanTotNghiepDbContext db;
        protected GenericRepository<Examination> _genericRepository;
        public ExamRepository(LuanVanTotNghiepDbContext db)
        {
            this.db = db;
        }

        public GenericRepository<Examination> GenericRepository
        {
            get
            {
                if(this._genericRepository == null)
                {
                    this._genericRepository = new GenericRepository<Examination>(this.db);
                }
                return this._genericRepository;
            }
        }

        public async Task<Examination> Get(int id)
        {
            return await db.Examinations
                .Where(x => x.ID == id)
                .Include(x => x.Center)
                .Include(x => x.ExaminationInformationsNavigation)
                .ThenInclude(x => x.StudentsNavigation)
                .SingleOrDefaultAsync();
        }
    }
}
