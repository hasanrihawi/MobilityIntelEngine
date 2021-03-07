using com.API.Models;
using com.Shared.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Service.DataAccess.Repository
{
    public class AppRepository<T> : IBaseRepository<T>
                          where T : BaseEntity, new()
    {
        protected readonly DbContext _context;
        protected readonly ICurrentRequestData currentRequestData;
        protected readonly long currentUser = 1;

        public AppRepository(DbContext context, IHttpContextAccessor accessor, ICurrentRequestData currentRequestData)
        {
            _context = context;

            if (currentRequestData != null && currentRequestData.UserId != null)
            {
                currentUser = currentRequestData.UserId.Value;
            }
        }

        public async Task<T> AddAsync(T entity)
        {
            if (entity is IBaseAudit baseAudit)
            {
                baseAudit.CreatedById = currentUser;
            }
            await _context.Set<T>().AddAsync(entity);
            //await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            //await _context.SaveChangesAsync();
        }

        public Task<T> GetByReferenceIdAsync(Guid referenceId, bool eager = true)
        {
            var query = _context.Set<T>().AsQueryable();

            if (eager)
            {
                foreach (var property in _context.Model.FindEntityType(typeof(T)).GetNavigations())
                    query = query.Include(property.Name);
            }

            return query.SingleOrDefaultAsync(e => e.ReferenceId == referenceId);
        }

        private IQueryable<T> IncludeOneChildLevel(IQueryable<T> query, INavigation property)
        {
            try
            {
                if (property.ClrType.GenericTypeArguments.Count() > 0)
                    foreach (var childProp in _context.Model.FindEntityType(property.ClrType.GenericTypeArguments[0]).GetNavigations())
                        query = query.Include($"{property.Name}.{childProp.Name}");
                else
                    foreach (var childProp in _context.Model.FindEntityType(property.ClrType).GetNavigations())
                        query = query.Include($"{property.Name}.{childProp.Name}");
            }
            catch (Exception)
            {

            }

            return query;
        }

        public Task<T> GetByIdAsync(long id, bool eager = true)
        {
            var query = _context.Set<T>().AsQueryable();
            if (eager)
            {
                foreach (var property in _context.Model.FindEntityType(typeof(T)).GetNavigations())
                    query = query.Include(property.Name);
            }
            return query.SingleOrDefaultAsync(e => e.Id == id);
        }

        public Task<T> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate, bool eager = true)
        {
            var query = _context.Set<T>().AsQueryable();
            if (eager)
            {
                foreach (var property in _context.Model.FindEntityType(typeof(T)).GetNavigations())
                    query = query.Include(property.Name);
            }
            return query.SingleOrDefaultAsync(predicate);
        }

        public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool eager = true)
        {
            var query = _context.Set<T>().AsQueryable();
            if (eager)
            {
                foreach (var property in _context.Model.FindEntityType(typeof(T)).GetNavigations())
                    query = query.Include(property.Name);
            }
            return query.FirstOrDefaultAsync(predicate);
        }

        public Task<SearchResult<T>> SearchAsync(ISpecification<T> specification = null)
        {
            return ApplySpecification(specification);
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _context.Set<T>().Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;

            return entity;
        }



        private Task<SearchResult<T>> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetSearch(_context.Set<T>().AsQueryable(), spec);
        }

        public async Task DeleteByReferenceIdAsync(Guid referenceId)
        {
            var itemToDelete = await GetByReferenceIdAsync(referenceId, false);
            if (itemToDelete == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);
            await DeleteAsync(itemToDelete);
        }

        public async Task MarkAsDeletedAsync(Guid referenceId)
        {
            T entity = await GetByReferenceIdAsync(referenceId, false);
            _context.Set<T>().Attach(entity);
            entity.IsDeleted = true;
            _context.Entry(entity).Property(x => x.IsDeleted).IsModified = true;
        }

        public async Task BulkInsert(List<T> entities)
        {
            _context.ChangeTracker.AutoDetectChangesEnabled = false;

            await _context.Set<T>().AddRangeAsync(entities);

            _context.ChangeTracker.AutoDetectChangesEnabled = true;
        }

        public async Task BulkUpdate(List<T> entities)
        {
            _context.ChangeTracker.AutoDetectChangesEnabled = false;

            _context.Set<T>().UpdateRange(entities);

            _context.ChangeTracker.AutoDetectChangesEnabled = true;
        }

        public async Task<T> PatchAsync(T entity, params Expression<Func<T, object>>[] updatedProperties)
        {
            var local = _context.Set<T>().Local.FirstOrDefault(entry => entry.Id.Equals(entity.Id));

            // check if local is not null 
            if (local != null)
            {
                // detach
                _context.Entry(local).State = EntityState.Detached;
            }

            _context.Set<T>().Attach(entity);

            var dbEntityEntry = _context.Entry(entity);
            if (updatedProperties.Any())
            {
                foreach (var property in updatedProperties)
                {
                    dbEntityEntry.Property(property).IsModified = true;
                }
            }

            return entity;
        }

        public Task<int> CountAsync(ISpecification<T> specification = null)
        {
            return SpecificationEvaluator<T>.Count(_context.Set<T>().AsQueryable(), specification);
        }
    }
}
