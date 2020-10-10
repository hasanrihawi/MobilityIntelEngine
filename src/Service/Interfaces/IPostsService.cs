
using com.API.Models;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IPostsService : IBaseService
    {
        Task<PostForReturn> Add(PostForAdd objFoAdd);
    }
}
