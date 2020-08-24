using Microsoft.AspNetCore.Http;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using com.Shared.Core;

namespace Service.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _accessor;
        private readonly ICurrentRequestData _currentRequestData;
        private Hashtable _repositories;

        public UnitOfWork(ApplicationDbContext context, IHttpContextAccessor accessor, ICurrentRequestData currentRequestData)
        {
            _context = context;
            _accessor = accessor;
            _currentRequestData = currentRequestData;
        }

        public async Task<int> CompleteAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                ex.Entries.ToList().ForEach(x => x.State = EntityState.Detached);
                throw;
            }
        }

        public IBaseRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            if (_repositories == null)
                _repositories = new Hashtable();

            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(AppRepository<>);

                var repositoryInstance =
                    Activator.CreateInstance(repositoryType
                        .MakeGenericType(typeof(TEntity)), _context, _accessor, _currentRequestData);

                _repositories.Add(type, repositoryInstance);
            }

            return (IBaseRepository<TEntity>)_repositories[type];
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
