using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IReactionService
    {
        Task AddLike(Guid postReferenceId);
        Task DeleteLike(Guid postReferenceId);

        Task<SearchResult<ReactionForReturn>> GetReactionsByPostReferenceId(Guid postReferenceId);
    }
}
