using Aegis.Core.EngineTypes;
using Aegis.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Rules
{
    public class CEOOverrideRule:IAccessRule
    {
        public string Name => "CEO Override Rule";
        public int Priority => 70;

        public RuleOutcome Evaluate(AccessContext accessContext)
        {
            if (accessContext == null) throw new ArgumentNullException(nameof(accessContext));

            if (accessContext.User.Role == Role.CEO)
                return RuleOutcome.Allow("CEO override");
            return RuleOutcome.NotApplicable();
        }

    }
}
