using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IUserTopicsService : IBaseService
    {

        Task<List<TopicForReturn>> GetTopicsCurrentUser();

        Task AddTopic(string topicName);
        Task AddTopics(List<string> topics);

        Task DeleteTopic(string topicName);
    }
}
