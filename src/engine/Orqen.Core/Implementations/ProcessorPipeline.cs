using Orqen.Abstractions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Core.Implementations
{
    public sealed class ProcessorPipeline
    {
        public async Task ExecuteAsync(
            IReadOnlyList<IProcessor> processors,
            IExecutionContext context,
            CancellationToken cancellationToken = default)
        {
            var index = 0;

            async Task Next()
            {
                if (index >= processors.Count)
                    return;

                var processor = processors[index++];

                await processor.ProcessAsync(
                    context,
                    Next,
                    cancellationToken);
            }

            await Next();
        }
    }
}
