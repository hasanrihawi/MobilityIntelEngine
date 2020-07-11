using com.Service.Contracts;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.Service
{
    public static class AddService
    {
        public static void AddServiceClient(this IServiceCollection builder)
        {
            builder.AddTransient<IService, Service>();
        }
    }
}
