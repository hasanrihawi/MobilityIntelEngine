using com.API.Models;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Interfaces;
using System.Threading.Tasks;

namespace Service.DataAccess.Repository
{
    public class SqlCommandRepository : ISqlCommandRepository
    {
        protected readonly DbContext _context;

        public SqlCommandRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<int> ExecuteSqlCommandAsync(CommandForExecute commandForExecute)
        {
            return await _context.Database.ExecuteSqlRawAsync(commandForExecute.CommandText);
        }

    }
}
