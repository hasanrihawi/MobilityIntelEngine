using AutoMapper;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;

namespace com.Service
{
    public class CategoriesService : BaseService<Category>, ICategoriesService
    {
        public CategoriesService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {
            
        }

    }
}
