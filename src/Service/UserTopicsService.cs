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
    public class UserTopicsService : BaseService<Brand>, IUserTopicsService
    {
        public UserTopicsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task AddTopic(string topicName)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            if (string.IsNullOrEmpty(topicName))
                return;

            var userInfo = await unitOfWork.Repository<User>().GetByIdAsync(currentRequestData.UserId.Value);

            var spec = new SearchCriteriaSpec<Topic>();
            spec.AddCriteria(x => x.Name == topicName);
            var existTopicResult = await unitOfWork.Repository<Topic>().SearchAsync(spec);
            Topic topicToAdd = null;
            if (existTopicResult.TotalCount > 0)
                topicToAdd = existTopicResult.Result[0];
            else
            {
                topicToAdd = await unitOfWork.Repository<Topic>().AddAsync(new Topic()
                {
                    Name = topicName,
                });
                await unitOfWork.CompleteAsync();
            }

            if (!userInfo.Topics.Any(c => c.TopicId == topicToAdd.Id))
            {
                userInfo.Topics.Add(new UserTopic() { TopicId = topicToAdd.Id, UserId = userInfo.Id, Sort = 0 });

                await unitOfWork.Repository<User>().UpdateAsync(userInfo);

                await unitOfWork.CompleteAsync();
            }
        }

        public async Task AddTopics(List<string> topics)
        {
            foreach (var topic in topics)
                await AddTopic(topic);
        }

        public async Task DeleteTopic(string topicName)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new ArgumentNullException("currentRequestData.UserId");

            var userInfo = await unitOfWork.Repository<User>().GetByIdAsync(currentRequestData.UserId.Value);

            var spec = new SearchCriteriaSpec<Topic>();
            spec.AddCriteria(x => x.Name == topicName);
            var existTopicResult = await unitOfWork.Repository<Topic>().SearchAsync(spec);
            if (existTopicResult.TotalCount > 0)
            {
                userInfo.Topics = userInfo.Topics.Where(c => c.TopicId != existTopicResult.Result[0].Id).ToList();

                await unitOfWork.Repository<User>().UpdateAsync(userInfo);

                await unitOfWork.CompleteAsync();
            }
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }

        public async Task<List<TopicForReturn>> GetTopicsCurrentUser()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
            spec.AddCriteria(c => c.Id == currentRequestData.UserId.Value);
            spec.AddInclude("Topics.Topic");

            var users = await unitOfWork.Repository<User>().SearchAsync(spec);
            var user = users.Result.FirstOrDefault();

            var userTopicsList = mapper.Map<List<TopicForReturn>>(user.Topics.Select(c => c.Topic).OrderBy(x => x.Name));

            foreach (var topicName in userTopicsList)
            {
                var postSpec = new SearchCriteriaSpec<Post>();
                postSpec.AddInclude("Topics.Topic");
                postSpec.AddCriteria(x => x.Topics.Any(x => x.Topic.Name.ToLower() == topicName.Name.ToLower()));
                var result = await unitOfWork.Repository<Post>().CountAsync(postSpec);
                topicName.NewTopicsCount = result;
            }
            return userTopicsList;
        }
    }
}
