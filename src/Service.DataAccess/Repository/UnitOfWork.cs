using Microsoft.AspNetCore.Http;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using com.Shared.Core;
using Microsoft.Extensions.Logging;

namespace Service.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _accessor;
        private readonly ICurrentRequestData _currentRequestData;
        private Hashtable _repositories;
        private Hashtable _readRepositories;
        private Hashtable _sqlCommandRepositories;

        public ApplicationDbContext Context { get { return _context; } }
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
                //this.Log().LogError(ex, "UnitOfWork-DbUpdateConcurrencyException");
                throw;
            }
            catch (DbUpdateException ex)
            {
                ex.Entries.ToList().ForEach(x => x.State = EntityState.Detached);
                this.Log().LogError(ex, "UnitOfWork-DbUpdateException");
                throw;
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "UnitOfWork");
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


        public IBaseReadRepository ReadRepository()
        {
            if (_readRepositories == null)
                _readRepositories = new Hashtable();

            var type = typeof(ReadRepository).Name;

            if (!_readRepositories.ContainsKey(type))
            {
                var repositoryType = typeof(ReadRepository);

                var repositoryInstance =
                    Activator.CreateInstance(repositoryType, _context);

                _readRepositories.Add(type, repositoryInstance);
            }

            return (IBaseReadRepository)_readRepositories[type];
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public ISqlCommandRepository SqlCommandRepository()
        {
            if (_sqlCommandRepositories == null)
                _sqlCommandRepositories = new Hashtable();

            var type = typeof(SqlCommandRepository).Name;

            if (!_sqlCommandRepositories.ContainsKey(type))
            {
                var repositoryType = typeof(SqlCommandRepository);

                var repositoryInstance =
                    Activator.CreateInstance(repositoryType, _context);

                _sqlCommandRepositories.Add(type, repositoryInstance);
            }

            return (ISqlCommandRepository)_sqlCommandRepositories[type];
        }
    }
}
