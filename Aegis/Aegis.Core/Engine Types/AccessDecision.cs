using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.EngineTypes
{
    public sealed class AccessDecision
    {
        public Decision FinalDecision { get; }
        public DecisionTrace Trace { get; }

        public AccessDecision(Decision finalDecision, DecisionTrace trace)
        {
            if (trace == null) throw new ArgumentNullException(nameof(trace));

            FinalDecision = finalDecision;
            Trace = trace;
        }
    }
}
