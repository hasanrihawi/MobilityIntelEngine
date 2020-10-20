using com.API.Models.ReturnModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IImportService
    {
        Task<ImportForReturn> Import(Stream stream, string categoryName);
    }
}
