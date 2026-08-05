using Orqen.Abstractions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Core.Implementations
{
    public sealed class ProcessorProvider : IProcessorProvider
    {
        private readonly IEnumerable<IProcessor> _processors;

        public ProcessorProvider(
            IEnumerable<IProcessor> processors)
        {
            _processors = processors;
        }

        public IReadOnlyCollection<IProcessor> GetProcessors()
        {
            return _processors.ToArray();
        }
    }
}
