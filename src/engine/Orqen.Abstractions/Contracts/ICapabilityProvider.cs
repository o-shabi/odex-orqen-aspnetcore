using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Abstractions.Contracts
{
    public interface ICapabilityProvider
    {
        IReadOnlyCollection<Type> GetCapabilities(Type requestType);
    }
}
