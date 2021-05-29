using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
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

        public async Task<SummaryTopicForReturn> GetSummaryTopic(string topicName)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var user = await getCurrentUser();
            var result = new SummaryTopicForReturn();

            if (string.IsNullOrEmpty(topicName))
                return result;

            topicName = topicName.Replace("#", "").Replace("_", " ");

            result.Name = topicName;

            ///Search for topic
            var spec = new SearchCriteriaSpec<Topic>();
            spec.AddCriteria(x => x.Name.ToLower().Equals(topicName.ToLower()));
            var topics = await unitOfWork.Repository<Topic>().SearchAsync(spec);

            if (!topics.Result.Any())
                return result;

            var topic = topics.Result.FirstOrDefault();
            result.Name = topic.Name;
            result.ReferenceId = topic.ReferenceId.ToString();

            ///Count intetersted
            var SpecTopicUser = new SearchCriteriaSpec<User>();
            SpecTopicUser.AddInclude("Topics");
            SpecTopicUser.AddCriteria(x => x.Topics.Any(x => x.TopicId == topic.Id));
            result.InterestedCount = await unitOfWork.Repository<User>().CountAsync(SpecTopicUser);

            result.IsFollowing = user.Topics.Any(t => t.TopicId == topic.Id);

            ///Search for product
            var SpecProduct = new SearchCriteriaSpec<Product>();
            SpecProduct.AddInclude("Editions");
            SpecProduct.AddInclude("Editions.Attributes");
            SpecProduct.AddInclude("Editions.Attributes.AttributeName");
            SpecProduct.AddInclude("Editions.Attributes.AttributeValue");
            SpecProduct.AddCriteria(x => x.Name.ToLower().Equals(topicName.ToLower()));
            var productResult = await unitOfWork.Repository<Product>().SearchAsync(SpecProduct);

            if (productResult.Result.Any())
            {
                var product = productResult.Result.First();
                result.ProductReferenceId = product.ReferenceId.ToString();

                if (product.Editions.Any())
                {
                    result.Editions = mapper.Map<List<EditionForReturn>>(product.Editions);
                    result.Editions = result.Editions.Where(c => c.CurrentAverage > 0).ToList();
                    if(result.Editions.Any())
                    {
                        result.MinPrice = result.Editions.Min(c => c.CurrentAverage);
                        result.MaxPrice = result.Editions.Max(c => c.CurrentAverage);
                        result.EditionCount = result.Editions.Count;
                    }    
                }
            }

            return result;
        }

        private async Task<User> getCurrentUser()
        {
            if (currentRequestData.UserReferenceId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NoUserIdFound);

            var spec = new SearchCriteriaSpec<User>();
            spec.AddInclude(x => x.Business);
            spec.AddInclude(x => x.Topics);
            spec.AddCriteria(x => x.ReferenceId == currentRequestData.UserReferenceId.Value);
            var result = await unitOfWork.Repository<User>().SearchAsync(spec);

            var user = result.Result.FirstOrDefault();

            if (user == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.UserNotRegistered);

            return user;
        }
    }
}
