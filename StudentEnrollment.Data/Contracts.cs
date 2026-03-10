using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollment.Data
{
    public interface IGenericrepository<TEntity> where TEntity: BaseEntity
    {
        Task<TEntity> GetEntityAsync(int? id);
        Task<List<TEntity>> GetAllAsync();
        Task<TEntity> AddAsync(TEntity entity);
        Task<bool> DeleteAsync(int? id);
        Task UpdateAsync(TEntity entity);
        Task<bool> ExistsEntity(int id);
    }
}
