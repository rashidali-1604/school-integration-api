using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolIntegration.Application.Repositories;
using SchoolIntegration.Application.Wrappers;
using SchoolIntegration.Infrastructure.Context;

namespace SchoolIntegration.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IList<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync().ConfigureAwait(false);
        }

        public async Task<T> FindAsync(Guid id)
        {
            return await _context.Set<T>().FindAsync(id).ConfigureAwait(false);
        }

        public IQueryable<T> FindBy(Expression<Func<T, bool>> where)
        {
            return _context.Set<T>().Where(where);
        }

        public async Task<IList<T>> FindByAsync(Expression<Func<T, bool>> where)
        {
            return await _context.Set<T>().Where(where).ToListAsync().ConfigureAwait(false);
        }

        public async Task<ITransactionResult> CreateAsync(T entity, bool autoSaveAll = true)
        {
            try
            {
                await _context.Set<T>().AddAsync(entity).ConfigureAwait(false);

                if (!autoSaveAll)
                {
                    return new SuccessfulTransactionResult();
                }

                await _context.SaveChangesAsync().ConfigureAwait(false);
                return new SuccessfulTransactionResult();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return new FailedTransactionResult(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                return new FailedTransactionResult(ex.InnerException?.Message ?? ex.Message);
            }
            catch (Exception ex)
            {
                return new FailedTransactionResult(ex.Message);
            }
        }

        public async Task<ITransactionResult> UpdateAsync(T entity, bool autoSaveAll = true)
        {
            try
            {
                _context.Set<T>().Update(entity);

                if (!autoSaveAll)
                {
                    return new SuccessfulTransactionResult();
                }

                await _context.SaveChangesAsync().ConfigureAwait(false);
                return new SuccessfulTransactionResult();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return new FailedTransactionResult(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                return new FailedTransactionResult(ex.InnerException?.Message ?? ex.Message);
            }
            catch (Exception ex)
            {
                return new FailedTransactionResult(ex.Message);
            }
        }

        public async Task<ITransactionResult> SaveAllAsync()
        {
            try
            {
                if (_context.ChangeTracker.HasChanges())
                {
                    await _context.SaveChangesAsync().ConfigureAwait(false);
                }

                return new SuccessfulTransactionResult();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return new FailedTransactionResult(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                return new FailedTransactionResult(ex.InnerException?.Message ?? ex.Message);
            }
            catch (Exception ex)
            {
                return new FailedTransactionResult(ex.Message);
            }
        }
    }
}
