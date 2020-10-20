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
    public class CommentsService : BaseService<Comment>, ICommentsService
    {
        public CommentsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<CommentForReturn> AddComment(CommentForAdd objFoAdd)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var spec = new SearchCriteriaSpec<Post>();
            spec.AddCriteria(x => x.ReferenceId == objFoAdd.PostReferenceId);
            var existPostResult = await unitOfWork.Repository<Post>().SearchAsync(spec);

            if (existPostResult.TotalCount == 0)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var existPost = existPostResult.Result[0];

            var entity = mapper.Map<Comment>(objFoAdd);
            entity.UserId = currentRequestData.UserId.Value;
            entity.Post = existPost;

            var commentToAdd = await unitOfWork.Repository<Comment>().AddAsync(entity);
            await unitOfWork.CompleteAsync();

            return mapper.Map<CommentForReturn>(commentToAdd);
        }

        public async Task DeleteComment(Guid referenceId)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var comment = await unitOfWork.Repository<Comment>().GetByReferenceIdAsync(referenceId);

            if (comment.UserId != currentRequestData.UserId.Value)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NotAuthorized);


            await unitOfWork.Repository<Comment>().MarkAsDeletedAsync(referenceId);
            await unitOfWork.CompleteAsync();
        }

        public async Task<CommentForReturn> UpdateCommnet(CommentForReturn objForReturn)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var comment = await unitOfWork.Repository<Comment>().GetByReferenceIdAsync(objForReturn.ReferenceId);

            if (comment.UserId != currentRequestData.UserId.Value)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NotAuthorized);

            var finalEntity = mapper.Map(objForReturn, comment);

            var result = await unitOfWork.Repository<Comment>().UpdateAsync(finalEntity);
            await unitOfWork.CompleteAsync();

            return mapper.Map<CommentForReturn>(result);
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }
    }
}
