using Aegis.Core.EngineTypes;
using Aegis.Core.Models;

namespace Aegis.Rules
{
    public class ActionAuthorizationRule : IAccessRule
    {
        public string Name => "Action Authorization Rule";
        public int Priority => 75;

        public RuleOutcome Evaluate(AccessContext accessContext)
        {
            if (accessContext == null) throw new ArgumentNullException(nameof(accessContext));

            if (accessContext.Request.Action != ActionType.InspectZone)
                return RuleOutcome.NotApplicable();
            else if (accessContext.User.Role == Role.CEO || accessContext.User.Role == Role.SecurityManager)
                return RuleOutcome.Allow("Authorized role for zone inspection.");
            else
                return RuleOutcome.HardDeny("Only CEO or SecurityManager may inspect a zone.");
        }

    }
}
