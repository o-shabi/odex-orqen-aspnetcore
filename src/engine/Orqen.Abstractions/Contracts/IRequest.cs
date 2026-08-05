using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Abstractions.Contracts
{
    public interface IRequest
    {
    }

    public interface IRequest<out TResult> : IRequest
    {
    }

}
