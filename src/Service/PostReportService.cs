using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class PostReportService : IPostReportService
    {
        private readonly ICurrentRequestData currentRequestData;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public PostReportService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task Add(PostReportForAdd model)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var post = await unitOfWork.Repository<Post>().GetByReferenceIdAsync(model.PostReferenceId, false);

            if (post == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var postReport = await unitOfWork.Repository<PostReport>().FirstOrDefaultAsync(x => x.PostId == post.Id && x.CreatedById == currentRequestData.UserId.Value);

            if (postReport != null)
                return;

            var entity = mapper.Map<PostReport>(model);
            entity.Post = post;
            entity.PostId = post.Id;
            entity.CreatedById = currentRequestData.UserId.Value;

            await unitOfWork.Repository<PostReport>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
        }

        public async Task<SearchResult<PostReportForReturn>> Find(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<PostReport>();
            spec.AddInclude("Post");
            spec.AddInclude("CreatedBy");
            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            var result = await unitOfWork.Repository<PostReport>().SearchAsync(spec);
            return mapper.Map<SearchResult<PostReportForReturn>>(result);
        }
    }
}
