
using com.API.Models;
using System;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ICommentsService : IBaseService
    {
        Task<CommentForReturn> AddComment(CommentForAdd objFoAdd);

        Task<CommentForReturn> UpdateCommnet(CommentForReturn objFoAdd);

        Task DeleteComment(Guid referenceId);
    }
}
