using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace com.Service
{
    public class TopicsService : BaseService<Topic>, ITopicsService
    {
        public TopicsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Topic>();

            //if (searchCriteria?.TopicName != null)
            //{
            //    var topic = searchCriteria?.TopicName.ToLower();
            //    spec.AddCriteria(x => x.Name.ToLower().Contains(topic));
            //}

            var result = await unitOfWork.Repository<Topic>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }
}
