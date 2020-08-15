using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Threading.Tasks;

namespace com.Service
{
    public class EditionsService : BaseService<Edition>, IEditionsService
    {
        public EditionsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        //public async Task<EditionForReturn> Add(EditionForAdd objFoAdd)
        //{
        //    var entity = mapper.Map<Edition>(objFoAdd);
        //    var brand = await unitOfWork.Repository<Brand>().SingleOrDefaultAsync(x => x.Name.ToLower() == objFoAdd.BrandName.ToLower());
        //    entity.Brand = brand;
        //    var category = await unitOfWork.Repository<Category>().SingleOrDefaultAsync(x => x.Name.ToLower() == objFoAdd.CategoryName.ToLower());
        //    entity.Category = category;
        //    var result = await unitOfWork.Repository<Edition>().AddAsync(entity);
        //    await unitOfWork.CompleteAsync();
        //    return mapper.Map<EditionForReturn>(result);
        //}

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Edition>();
            if (searchCriteria?.EditionName != null)
                spec.AddCriteria(x => x.Name.Contains(searchCriteria.EditionName));

            var result = await unitOfWork.Repository<Edition>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }

}
