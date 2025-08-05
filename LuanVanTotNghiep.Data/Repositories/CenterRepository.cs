using LuanVanTotNghiep.Data.Interfaces.Repositories;
using LuanVanTotNghiep.Data.ModelHelper.CenterFilterCriteria;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class CenterRepository : ICenterRepository
    {
        protected readonly LuanVanTotNghiepDbContext db;
        protected GenericRepository<Center> _centerGenericRepository;

        public CenterRepository(LuanVanTotNghiepDbContext _db)
        {
            this.db = _db;
        }

        public GenericRepository<Center> GenericRepository
        {
            get
            {
                if (this._centerGenericRepository == null)
                {
                    this._centerGenericRepository = new GenericRepository<Center>(this.db);
                }
                return this._centerGenericRepository;
            }
        }

        public IEnumerable<Center> Filter(CenterFilterCriteria data)
        {
            IQueryable<Center> query = this.db.Centers;
            if (data.IsDeleted)
            {
                query = query.Where(x => x.DeletedAt != null);
            }
            if(data.Name != null)
            {
                query = query.Where(x => x.Name.ToLower().Contains(data.Name.ToLower()));
            }
            if(data.Email != null)
            {
                query = query.Where(x => x.Email.ToLower().Contains(data.Email.ToLower()));
            }
            if(data.PhoneNumber != null)
            {
                query = query.Where(x => x.PhoneNumber.Contains(data.PhoneNumber));
            }
            if(data.Manager != null)
            {
                query = query.Where(x => x.Manager.ToLower().Contains(data.Manager.ToLower()));
            }
            if (data.CreatedAt != null)
            {
                query = query.Where(x => (x.CreatedAt ?? DateTime.Now).Day == (data.CreatedAt??DateTime.Now).Day && (x.CreatedAt ?? DateTime.Now).Month == (data.CreatedAt ?? DateTime.Now).Month && (x.CreatedAt ?? DateTime.Now).Year == (data.CreatedAt ?? DateTime.Now).Year);
            }
            return query.AsEnumerable();
        }
    }
}
