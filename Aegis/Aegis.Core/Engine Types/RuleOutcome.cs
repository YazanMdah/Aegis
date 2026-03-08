using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.EngineTypes
{
    public sealed class RuleOutcome
    {
        public DecisionKind Kind { get; }
        public string Reason { get; }

        private RuleOutcome(DecisionKind kind, string reason = "")
        {
            Kind = kind;
            Reason = reason;
        }

        public static RuleOutcome NotApplicable(string reason = "")
        {
            return new RuleOutcome(DecisionKind.None, reason);
        }

        public static RuleOutcome Allow(string reason = "")
        {
            return new RuleOutcome(DecisionKind.Allow, reason);
        }

        public static RuleOutcome SoftDeny(string reason)
        {
            return new RuleOutcome(DecisionKind.DenySoft, reason);
        }

        public static RuleOutcome HardDeny(string reason)
        {
            return new RuleOutcome(DecisionKind.DenyHard, reason);
        }
    }
}
