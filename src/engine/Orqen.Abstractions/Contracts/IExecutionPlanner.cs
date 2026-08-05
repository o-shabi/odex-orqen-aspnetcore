using System;
using System.Collections.Generic;
using System.Text;

namespace Orqen.Abstractions.Contracts
{
    public interface IExecutionPlanner
    {
        IExecutionPlan Build(IExecutionContext context);
    }
}
