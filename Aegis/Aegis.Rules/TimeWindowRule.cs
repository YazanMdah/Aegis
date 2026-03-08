using Aegis.Core.EngineTypes;
using Aegis.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Rules
{
    public class TimeWindowRule : IAccessRule
    {
        public string Name => "Time Window Rule";
        public int Priority => 50;

        public RuleOutcome Evaluate(AccessContext context)
        {
            int hour = context.Request.Timestamp.Hour;
            int? startHour = context.Zone.StartHour;
            int? endHour = context.Zone.EndHour;

            if ((endHour != null && startHour != null) && 
                (hour < startHour || hour > endHour))
                return RuleOutcome.SoftDeny("Access outside allowed hours");

            return RuleOutcome.NotApplicable();
        }
    }
}
