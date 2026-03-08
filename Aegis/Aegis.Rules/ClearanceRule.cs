using Aegis.Core.EngineTypes;
using Aegis.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Rules
{
    public class ClearanceRule : IAccessRule
    {
        public string Name => "Clearance Rule";
        public int Priority => 90;

        public RuleOutcome Evaluate(AccessContext accessContext)
        {
            if (accessContext == null) throw new ArgumentNullException(nameof(accessContext));

            if (accessContext.User.ClearanceLevel < accessContext.Zone.RequiredClearance)
                return RuleOutcome.HardDeny(
                    $"User clearance ({accessContext.User.ClearanceLevel}) is below required level ({accessContext.Zone.RequiredClearance})"
                );
            return RuleOutcome.NotApplicable();
        }
    }
}
