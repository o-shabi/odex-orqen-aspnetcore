using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Abstractions.Contracts
{
    public interface IProcessor
    {
        int Order { get; }

        bool CanProcess(IExecutionContext context);

        Task ProcessAsync(
            IExecutionContext context,
            Func<Task> next,
            CancellationToken cancellationToken);
    }

    public interface IProcessor<in TCapability> : IProcessor
    where TCapability : ICapability
    {
    }
}
