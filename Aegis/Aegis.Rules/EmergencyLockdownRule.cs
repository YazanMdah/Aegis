using Aegis.Core.EngineTypes;
using Aegis.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Rules
{
    public class EmergencyLockdownRule:IAccessRule
    {
        public string Name => "Emergency Lockdown Rule";
        public int Priority => 100;


        public RuleOutcome Evaluate(AccessContext accessContext)
        {
            if (accessContext == null) throw new ArgumentNullException(nameof(accessContext));

            if (accessContext.Zone.IsEmergency)
                return RuleOutcome.HardDeny($"{accessContext.Zone.Name} is under an EMERGENCY LOCKDOWN");
            return RuleOutcome.NotApplicable();
        }
    }
}
