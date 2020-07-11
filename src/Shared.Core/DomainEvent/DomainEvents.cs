using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using com.Shared.Core.AppSettings;
namespace com.Shared.Core.DomainEvent
{
    public static class DomainEvents
    {
        private static IServiceCollection Container { get; set; }
        public static void AddDomainEvents(this IServiceCollection provider ) {
            Container = provider;
        }


        //Raises the given domain event
        public static void Raise<T>(T args) where T : IDomainEvent
        {
            if (Container != null)
            {
                var service = Container.BuildServiceProvider().GetService<IHandles<T>>();
                service.Handle(args);
            } 
        }
    }
}