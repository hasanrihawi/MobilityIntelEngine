
using com.API.Models;
using System;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IPostsService : IBaseService
    {
        Task<SearchResult<PostForReturn>> GetUserPosts();
        Task<PostForReturn> Add(PostForAdd objFoAdd);
        Task<PostForReturn> GetByReferenceId(Guid referenceId);
        Task DeleteMyPost(Guid referenceId);
    }
}
