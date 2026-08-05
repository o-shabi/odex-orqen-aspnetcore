using Orqen.Abstractions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Core.Implementations
{
    public sealed class ReflectionCapabilityProvider
    : ICapabilityProvider
    {
        public IReadOnlyCollection<Type> GetCapabilities(
            Type requestType)
        {
            return requestType
                .GetInterfaces()
                .Where(x =>
                    typeof(ICapability)
                        .IsAssignableFrom(x))
                .ToArray();
        }
    }
}
