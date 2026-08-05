using Orqen.Abstractions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Core.Implementations
{
    public sealed class ExecutionEngine : IExecutionEngine
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IExecutionPlanner _planner;
        private readonly ProcessorPipeline _pipeline;

        public ExecutionEngine(
            IServiceProvider serviceProvider,
            IExecutionPlanner planner,
            ProcessorPipeline pipeline)
        {
            _serviceProvider = serviceProvider;
            _planner = planner;
            _pipeline = pipeline;
        }

        public async Task ExecuteAsync(
            IRequest request,
            CancellationToken cancellationToken = default)
        {
            var context = new ExecutionContext(
                request,
                _serviceProvider,
                cancellationToken);

            var plan = _planner.Build(context);

            await _pipeline.ExecuteAsync(
                plan.Processors,
                context,
                cancellationToken);
        }


        public async Task<TResult> ExecuteAsync<TResult>(
            IRequest<TResult> request,
            CancellationToken cancellationToken = default)
        {
            var context = new ExecutionContext(
                request,
                _serviceProvider,
                cancellationToken);

            var plan = _planner.Build(context);

            await _pipeline.ExecuteAsync(
                plan.Processors,
                context,
                cancellationToken);

            return (TResult)context.Result!;
        }
    }
}
