using com.Service.Contracts;
using com.Shared.Core;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class Service : IService
    {
        public ICurrentRequestData currentRequestData { get; }

        public Service( ICurrentRequestData currentRequestData)
        {
            this.currentRequestData = currentRequestData;
        }

        public Task<List<string>> Get()
        {
            throw new NotImplementedException();
        }
    }
}
