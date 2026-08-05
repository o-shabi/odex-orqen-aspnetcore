using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Abstractions.Contracts
{
    public interface IExecutionContext<TResponse>
    {
        IRequest Request { get; }

        TResponse? Result { get; set; }

        IServiceProvider Services { get; }

        IDictionary<object, object?> Items { get; }

        CancellationToken CancellationToken { get; }
    }
}
