using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Abstractions.Contracts
{
    public interface IExecutionEngine
    {
        Task ExecuteAsync(
            IRequest request,
            CancellationToken cancellationToken = default);

        Task<TResult> ExecuteAsync<TResult>(
            IRequest<TResult> request,
            CancellationToken cancellationToken = default);
    }
}
