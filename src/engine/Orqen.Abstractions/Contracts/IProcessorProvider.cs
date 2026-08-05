using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Abstractions.Contracts
{
    public interface IProcessorProvider
    {
        IReadOnlyCollection<IProcessor> GetProcessors();
    }
}
