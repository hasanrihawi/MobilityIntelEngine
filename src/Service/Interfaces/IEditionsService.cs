using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IEditionsService : IBaseService
    {
        //public Task<EditionForReturn> Add(EditionForAdd objFoAdd);

        Task<TReturn> GetById<TReturn>(int id);

        Task UpdatePrice(List<Edition> entity);
    }
}
