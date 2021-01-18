using com.API.Models;
using com.API.Models.SearchModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IEditionSearchEngineService
    {
        Task<EditionSearchForReturn> Search(EditionSearchCriteria search);
    }
}
