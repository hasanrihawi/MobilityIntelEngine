using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.DomainEvent
{
    public interface IHandles<T> where T : IDomainEvent
    {
        void Handle(T args);
    }
}
