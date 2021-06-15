using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReactionTypeEnum = Service.DataAccess.Model.ReactionTypeEnum;

namespace com.Service
{
    public class ReactionService : BaseService<Reaction>, IReactionService
    {
        private readonly INotificationService notificationService;

        public ReactionService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService)
            : base(currentRequestData, unitOfWork, mapper)
        {
            this.notificationService = notificationService;
        }

        public async Task AddLike(Guid postReferenceId)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var spec = new SearchCriteriaSpec<Post>();
            spec.AddCriteria(x => x.ReferenceId == postReferenceId);
            spec.AddInclude(x => x.Reactions);
            spec.AddInclude(x => x.User);
            var existPostResult = await unitOfWork.Repository<Post>().SearchAsync(spec);

            if (existPostResult.TotalCount == 0)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var existPost = existPostResult.Result.First();

            if (!existPost.Reactions.Any(c => c.ReactionType == ReactionTypeEnum.Like && c.UserId == currentRequestData.UserId.Value))
            {
                existPost.Reactions.Add(new Reaction()
                {
                    UserId = currentRequestData.UserId.Value,
                    ReactionType = ReactionTypeEnum.Like
                });

                existPost.ReactionLikeCount = existPost.Reactions.Count(c => c.ReactionType == ReactionTypeEnum.Like);

                await unitOfWork.Repository<Post>().UpdateAsync(existPost);
                await unitOfWork.CompleteAsync();

                _ = notificationService.SendNotification(currentRequestData.Authorization, new NotificationInfo()
                {
                    ListUser = new List<string>
                    {
                        existPost.User.ReferenceId.ToString()
                    },
                    Message = $"{currentRequestData.FullName} liked your post"
                });
            }
        }

        public async Task DeleteLike(Guid postReferenceId)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var spec = new SearchCriteriaSpec<Post>();
            spec.AddCriteria(x => x.ReferenceId == postReferenceId);
            spec.AddInclude(x => x.Reactions);
            var existPostResult = await unitOfWork.Repository<Post>().SearchAsync(spec);

            if (existPostResult.TotalCount == 0)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var existPost = existPostResult.Result.First();

            if (existPost.Reactions.Any(c => c.ReactionType == ReactionTypeEnum.Like && c.UserId == currentRequestData.UserId.Value))
            {
                existPost.Reactions = existPost.Reactions.Where(c => c.ReactionType == ReactionTypeEnum.Like && c.UserId != currentRequestData.UserId.Value).ToList();

                existPost.ReactionLikeCount = existPost.Reactions.Count(c => c.ReactionType == ReactionTypeEnum.Like);

                await unitOfWork.Repository<Post>().UpdateAsync(existPost);
                await unitOfWork.CompleteAsync();
            }
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }

        public async Task<SearchResult<ReactionForReturn>> GetReactionsByPostReferenceId(Guid postReferenceId)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var spec = new SearchCriteriaSpec<Reaction>();
            spec.AddInclude(c => c.User);
            spec.AddInclude(c => c.User.Business);
            spec.AddCriteria(x => x.Post.ReferenceId == postReferenceId);
            
            var result = await unitOfWork.Repository<Reaction>().SearchAsync(spec);


            return mapper.Map<SearchResult<ReactionForReturn>>(result);
        }
    }
}
