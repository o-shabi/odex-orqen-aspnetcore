using Orqen.Abstractions.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Core.Implementations
{
    public class ExecutionContext<TResponse> : IExecutionContext<TResponse>
    {
        public ExecutionContext(
            IRequest request,
            IServiceProvider services,
            CancellationToken cancellationToken = default)
        {
            Request = request ?? throw new ArgumentNullException(nameof(request));
            Services = services ?? throw new ArgumentNullException(nameof(services));
            CancellationToken = cancellationToken;
        }

        public IRequest Request { get; }

        public TResponse? Result { get; set; }

        public IServiceProvider Services { get; }

        public IDictionary<object, object?> Items { get; } = new Dictionary<object, object?>();

        public CancellationToken CancellationToken { get; }
    }
}
