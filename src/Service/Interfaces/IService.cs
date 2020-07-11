
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Contracts
{
    public interface IService
    {
        Task<List<string>> Get();
      
    }
}
