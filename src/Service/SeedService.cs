using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using System.Threading.Tasks;

namespace com.Service
{
    public class SeedService : ISeedService
    {
        protected readonly ICurrentRequestData currentRequestData;

        protected readonly IUnitOfWork unitOfWork;

        protected readonly IMapper mapper;

        public SeedService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<int> ExecuteSqlCommandAsync(CommandForExecute commandForExecute)
        {
            return await unitOfWork.SqlCommandRepository().ExecuteSqlCommandAsync(commandForExecute);
        }
    }
}
