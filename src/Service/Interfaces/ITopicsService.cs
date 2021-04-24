
using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ITopicsService : IBaseService
    {
        Task<SummaryTopicForReturn> GetSummaryTopic(string topicName);
    }
}
