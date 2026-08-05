using Orqen.Abstractions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Core.Implementations
{
    public sealed class ExecutionPlanner : IExecutionPlanner
    {
        private readonly IProcessorProvider _processorProvider;

        public ExecutionPlanner(
            IProcessorProvider processorProvider)
        {
            _processorProvider = processorProvider;
        }

        public IExecutionPlan Build(
            IExecutionContext context)
        {
            var processors = _processorProvider
                .GetProcessors()
                .Where(x => x.CanProcess(context))
                .OrderBy(x => x.Order)
                .ToList();

            return new ExecutionPlan(processors);
        }
    }
}
