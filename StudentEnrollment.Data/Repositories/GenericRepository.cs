
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace StudentEnrollment.Data.Repositories
{
    public class GenericRepository<TEntity> : IGenericrepository<TEntity> where TEntity : BaseEntity
    {
        public readonly StudentEnrollment_DBContext _dBContext;
        public GenericRepository(StudentEnrollment_DBContext dbCont) 
        {
            this._dBContext = dbCont;
        }
        private GenericRepository()
        {
        }

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await _dBContext.AddAsync(entity);
            await _dBContext.SaveChangesAsync();

            return entity;
        }

        public async Task<bool> DeleteAsync(int? id)
        {
            var entity = await GetEntityAsync(id);
            _dBContext.Set<TEntity>().Remove(entity);
            return await _dBContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsEntity(int id)
        {
            return await _dBContext.Set<TEntity>().AnyAsync(q => q.ID == id);
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _dBContext.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity> GetEntityAsync(int? id)
        {
            var result = await _dBContext.Set<TEntity>().FindAsync(id);
            return result;
        }

        public async Task UpdateAsync(TEntity entity)
        {
            _dBContext.Update(entity);
            await _dBContext.SaveChangesAsync();
        }
    }
}
