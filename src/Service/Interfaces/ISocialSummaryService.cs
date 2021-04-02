using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ISocialSummaryService
    {
        Task<SocialSummaryForReturn> GetSocialSummary();
        Task<SocialSummaryForReturn> GetSocialSummary(Guid referenceId);    
    }
}
