using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using SchoolIntegration.Application.Repositories;
using SchoolIntegration.Application.Wrappers;

namespace SchoolIntegration.Application.Services
{
    public class Service<T> : IService<T> where T : class
    {
        protected readonly IRepository<T> _repository;

        public Service(IRepository<T> repository)
        {
            _repository = repository;
        }

        public virtual async Task<IList<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync().ConfigureAwait(false);
        }

        public virtual async Task<T> FindAsync(Guid id)
        {
            return await _repository.FindAsync(id).ConfigureAwait(false);
        }

        public virtual IQueryable<T> FindBy(Expression<Func<T, bool>> where)
        {
            return _repository.FindBy(where);
        }

        public virtual async Task<IList<T>> FindByAsync(Expression<Func<T, bool>> where)
        {
            return await _repository.FindByAsync(where).ConfigureAwait(false);
        }

        public virtual async Task<ITransactionResult> CreateAsync(T entity, bool autoSaveAll = true)
        {
            return await _repository.CreateAsync(entity, autoSaveAll).ConfigureAwait(false);
        }

        public virtual async Task<ITransactionResult> UpdateAsync(T entity, bool autoSaveAll = true)
        {
            return await _repository.UpdateAsync(entity, autoSaveAll).ConfigureAwait(false);
        }

        public virtual async Task<ITransactionResult> SaveAllAsync()
        {
            return await _repository.SaveAllAsync().ConfigureAwait(false);
        }
    }
}
