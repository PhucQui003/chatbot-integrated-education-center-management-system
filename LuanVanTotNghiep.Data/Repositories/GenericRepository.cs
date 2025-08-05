using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Repositories
{
    public class GenericRepository<TModel> where TModel : class
    {
        internal LuanVanTotNghiepDbContext db;
        internal DbSet<TModel> dbSet;

        public GenericRepository(LuanVanTotNghiepDbContext _db)
        {
            this.db = _db;
            this.dbSet = db.Set<TModel>();
        }

        public virtual IEnumerable<TModel> Get(
            Expression<Func<TModel, bool>> condition = null,
            Func<IQueryable<TModel>, IOrderedQueryable<TModel>> orderBy = null,
            string includeProperties = ""
            )
        {
            IQueryable<TModel> query = dbSet;
            if (condition != null)
            {
                query = query.Where(condition);
            }

            foreach (var includeProperty in includeProperties.Split
            (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return orderBy(query).ToList();
            }
            else
            {
                return query.ToList();
            }
        }

        public virtual IEnumerable<TModel> Get(
            Expression<Func<TModel, bool>> condition = null,
            Func<IQueryable<TModel>, IOrderedQueryable<TModel>> orderBy = null,
            params Expression<Func<TModel, object>>[] includes
            )
        {
            IQueryable<TModel> query = dbSet;
            if (condition != null)
            {
                query = query.Where(condition);
            }

            foreach(var include in includes)
            {
                query = query.Include(include);
            }

            if (orderBy != null)
            {
                return orderBy(query).ToList();
            }
            else
            {
                return query.ToList();
            }

        }

        public async virtual Task<IEnumerable<TModel>> GetAsync(
            Expression<Func<TModel, bool>> condition = null,
            Func<IQueryable<TModel>, IOrderedQueryable<TModel>> orderBy = null,
            string includeProperties = ""
            )
        {
            IQueryable<TModel> query = dbSet;
            if (condition != null)
            {
                query = query.Where(condition);
            }

            foreach (var includeProperty in includeProperties.Split
            (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return await orderBy(query).ToListAsync();
            }
            else
            {
                return await query.ToListAsync();
            }
        }

        public async virtual Task<IEnumerable<TModel>> GetAsync(
            Expression<Func<TModel, bool>> condition = null,
            Func<IQueryable<TModel>, IOrderedQueryable<TModel>> orderBy = null,
            params Expression<Func<TModel, object>>[] includes
            )
        {
            IQueryable<TModel> query = dbSet;
            if (condition != null)
            {
                query = query.Where(condition);
            }

            foreach(var include in includes)
            {
                query = query.Include(include);
            }

            if (orderBy != null)
            {
                return await orderBy(query).ToListAsync();
            }
            else
            {
                return await query.ToListAsync();
            }

        }

        public virtual TModel GetByID(object id)
        {
            return dbSet.Find(id);
        }

        public virtual void Add(TModel entity)
        {
            dbSet.Add(entity);
        }

        public async virtual Task AddAsync(TModel entity)
        {
            await dbSet.AddAsync(entity);
        }

        public virtual void Delete(object id)
        {
            TModel entityToDelete = dbSet.Find(id);
            Delete(entityToDelete);
        }

        public virtual void Delete(TModel entityToDelete)
        {
            if (db.Entry(entityToDelete).State == EntityState.Detached)
            {
                dbSet.Attach(entityToDelete);
            }
            dbSet.Remove(entityToDelete);
        }

        public virtual void Update(TModel entityToUpdate)
        {
            dbSet.Attach(entityToUpdate);
            db.Entry(entityToUpdate).State = EntityState.Modified;
        }

        public async virtual Task<bool> AnyAsync(Expression<Func<TModel, bool>> expression)
        {
            return await dbSet.AnyAsync(expression);
        }

        public async Task<TModel> SingleOrDefaultAsync(
            Expression<Func<TModel, bool>> expression = null,
            params Expression<Func<TModel, object>>[] includes
            )
        {
            IQueryable<TModel> query = this.dbSet;

            foreach(var include in includes)
            {
                query = query.Include(include);
            }
            return await query.SingleOrDefaultAsync(expression);
        }

        public async Task<int> Count(Expression<Func<TModel, bool>> expression)
        {
            return await this.dbSet.CountAsync(expression);
        }
    }
}
