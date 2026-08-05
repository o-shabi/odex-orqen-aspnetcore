using Orqen.Abstractions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Core.Implementations
{
    public sealed class ExecutionPlan : IExecutionPlan
    {
        public ExecutionPlan(IEnumerable<IProcessor> processors)
        {
            Processors = processors
                .OrderBy(x => x.Order)
                .ToArray();
        }

        public IReadOnlyList<IProcessor> Processors { get; }
    }
}
