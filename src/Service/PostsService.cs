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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace com.Service
{
    public class PostsService : BaseService<Post>, IPostsService
    {
        private readonly INotificationService notificationService;

        public PostsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService)
            : base(currentRequestData, unitOfWork, mapper)
        {
            this.notificationService = notificationService;
        }

        public async Task<PostForReturn> Add(PostForAdd objFoAdd)
        {
            var entity = mapper.Map<Post>(objFoAdd);
            entity.UserId = currentRequestData.UserId.Value;

            await prepareMentions(objFoAdd, entity);
            await prepareTopics(objFoAdd, entity);

            var result = await unitOfWork.Repository<Post>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<PostForReturn>(result);
        }

        public async Task<PostForReturn> GetByReferenceId(Guid referenceId)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var spec = new SearchCriteriaSpec<Post>();
            spec.AddInclude("Topics.Topic");
            spec.AddInclude("Comments.User.Business");
            spec.AddInclude(x => x.Comments);
            spec.AddInclude(x => x.Reactions.Where(c => c.UserId == currentRequestData.UserId.Value));
            //spec.AddInclude("Reactions.User.Business");
            spec.AddInclude(x => x.User);
            spec.AddCriteria(x => x.ReferenceId == referenceId);

            var result = await unitOfWork.Repository<Post>().SearchAsync(spec);

            if (result.TotalCount > 0)
                return mapper.Map<PostForReturn>(result.Result[0]);


            throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);
        }

        public async Task<SearchResult<PostForReturn>> GetUserPosts()
        {
            var spec = new SearchCriteriaSpec<Post>();
            spec.AddInclude("Topics.Topic");
            spec.AddInclude("Comments.User.Business");
            spec.AddInclude(x => x.Comments);
            spec.AddInclude(x => x.User);
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);

            var result = await unitOfWork.Repository<Post>().SearchAsync(spec);
            return mapper.Map<SearchResult<PostForReturn>>(result);
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var currentUser = await getCurrentUser();


            var spec = new SearchCriteriaSpec<Post>();
            spec.AddInclude("Topics.Topic");
            spec.AddInclude("User.Business");
            spec.AddInclude("Comments.User.Business");
            spec.AddInclude("Attachments");
            spec.AddInclude(x => x.Comments);
            spec.AddInclude(x => x.Mentions);
            spec.AddInclude("Mentions.User");
            spec.AddInclude(x => x.User);
            spec.AddInclude(x => x.Reactions.Where(c => c.UserId == currentRequestData.UserId.Value));

            if (searchCriteria?.UserReferenceId != null)
                spec.AddCriteria(x => x.User.ReferenceId == searchCriteria.UserReferenceId);

            if (!string.IsNullOrWhiteSpace(searchCriteria?.PostDescription))
            {
                var postDescriptionKeywords = searchCriteria?.PostDescription.ToLower().Split(' ');
                foreach (var postDescriptionKeyword in postDescriptionKeywords.Where(x => !string.IsNullOrWhiteSpace(x)))
                    spec.AddCriteria(x => x.Description.ToLower().Contains(postDescriptionKeyword));
            }

            if (searchCriteria?.TopicName != null && searchCriteria?.TopicName.Length > 0)
            {
                Expression<Func<Post, bool>> postsCondition = c => false;
                foreach (var topicName in searchCriteria?.TopicName)
                    postsCondition = postsCondition.Or(x => x.Topics.Any(x => x.Topic.Name.ToLower() == topicName.ToLower()));
                spec.AddCriteria(postsCondition);
            }

            if (currentUser.UserBlocks.Any())
            {
                var blockedList = currentUser.UserBlocks.Select(c => c.BlockedUserId).ToList();
                spec.AddCriteria(x => !blockedList.Contains(x.UserId));
            }

            applySorting(searchCriteria, spec);
            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            var result = await unitOfWork.Repository<Post>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        private void applySorting(SearchCriteria searchCriteria, SearchCriteriaSpec<Post> spec)
        {
            switch (searchCriteria?.OrderByCriteria?.Keyword)
            {
                case KeywordEnum.CommentsCount:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(p => p.Comments.Count);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(p => p.Comments.Count);
                            break;
                    }
                    break;
                case KeywordEnum.None:
                default:
                    switch (searchCriteria.OrderByCriteria?.SortType)
                    {
                        case SortTypeEnum.ASC:
                            spec.ApplyOrderBy(p => p.CreatedDate);
                            break;
                        case SortTypeEnum.DESC:
                        default:
                            spec.ApplyOrderByDescending(p => p.CreatedDate);
                            break;
                    }
                    break;
            }
        }

        public async Task DeleteMyPost(Guid referenceId)
        {
            var post = await unitOfWork.Repository<Post>().GetByReferenceIdAsync(referenceId);
            if (post.User.ReferenceId != currentRequestData.UserReferenceId)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.NotAuthorized);

            await Delete(referenceId);
        }


        private async Task prepareMentions(PostForAdd objFoAdd, Post entity)
        {
            var fullMentionlist = objFoAdd.Mentions;
            var realMentions = extractMentions(objFoAdd.Description);

            List<MentionForAdd> finalList = new List<MentionForAdd>();
            foreach (var item in realMentions)
            {
                var mention = fullMentionlist.Where(d => d.Name == item).LastOrDefault();
                if (mention != null)
                    finalList.Add(new MentionForAdd
                    {
                        Name = mention.Name,
                        ReferenceId = mention.ReferenceId
                    });
            }

            objFoAdd.Mentions = finalList;

            foreach (var mention in objFoAdd.Mentions)
            {
                var spec = new SearchCriteriaSpec<User>();
                spec.AddCriteria(x => x.ReferenceId == mention.ReferenceId);
                var existUser = await unitOfWork.Repository<User>().SearchAsync(spec);

                if (existUser.Result.Any())
                {
                    var user = existUser.Result.First();

                    _ = notificationService.SendNotification(currentRequestData.Authorization, new NotificationInfo()
                    {
                        ListUser = new List<string>
                        {
                            user.ReferenceId.ToString()
                        },
                        Message = $"{currentRequestData.FullName} mentioned you in a post"
                    });

                    entity.Mentions.Add(new PostMention()
                    {
                        Name = mention.Name,
                        UserId = user.Id
                    });
                }
            }
        }

        private async Task prepareTopics(PostForAdd objFoAdd, Post entity)
        {
            var topicsFromDesc = extractTopics(objFoAdd.Description);
            foreach (var item in topicsFromDesc)
            {
                if (!objFoAdd.Topics.Any(d => d.Name == item))
                    objFoAdd.Topics.Add(new TopicForAdd { Name = item, });
            }

            foreach (var topic in objFoAdd.Topics)
            {
                var spec = new SearchCriteriaSpec<Topic>();
                spec.AddCriteria(x => x.Name == topic.Name);
                var existTopicResult = await unitOfWork.Repository<Topic>().SearchAsync(spec);
                Topic topicToAdd = null;
                if (existTopicResult.TotalCount > 0)
                    topicToAdd = existTopicResult.Result[0];
                else
                {
                    topicToAdd = await unitOfWork.Repository<Topic>().AddAsync(new Topic()
                    {
                        Name = topic.Name,
                    });
                    await unitOfWork.CompleteAsync();
                }
                entity.Topics.Add(new PostTopic()
                {
                    TopicId = topicToAdd.Id,
                });
            }
        }
        private List<string> extractMentions(string txt)
        {
            Regex rgx = new Regex(@"@(\w|@|-|\.)*", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            MatchCollection matches = rgx.Matches(txt);
            return matches.Select(c => c.Value.Replace("_", " ").Replace("@", "")).ToList();
        }

        private List<string> extractTopics(string txt)
        {
            Regex rgx = new Regex(@"#\w+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            MatchCollection matches = rgx.Matches(txt);
            return matches.Select(c => c.Value.Replace("_", " ").Replace("#", "")).ToList();
        }


        private async Task<User> getCurrentUser()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
            spec.AddCriteria(c => c.Id == currentRequestData.UserId.Value);
            spec.AddInclude("UserBlocks.BlockedUser");

            var users = await unitOfWork.Repository<User>().SearchAsync(spec);
            var user = users.Result.FirstOrDefault();

            return await unitOfWork.Repository<User>().GetByIdAsync(currentRequestData.UserId.Value);
        }

    }
}
