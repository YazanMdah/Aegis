using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.EngineTypes
{
    public class RuleTraceItem
    {
        public string RuleName { get; }
        public int Priority { get; }
        public DecisionKind Kind { get; }
        public string Reason { get; }

        public RuleTraceItem(string ruleName, int priority, DecisionKind kind, string reason)
        {
            RuleName = ruleName;
            Priority = priority;
            Kind = kind;
            Reason = reason;
        }
    }
}
