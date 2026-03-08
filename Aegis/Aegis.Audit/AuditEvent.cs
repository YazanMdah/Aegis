using Aegis.Core.EngineTypes;
using Aegis.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Audit
{
    public class AuditEvent
    {
        public string UserName { get; }
        public string ZoneName { get; }
        public ActionType Action { get; }
        public DateTime Timestamp { get; }
        public Decision FinalDecision { get; }
        public DecisionTrace Trace { get; }
        public Role UserRole { get; }
        public int UserClearance { get; }
        public int ZoneRequiredClearance { get; }
        public string ExecutionMessage { get; }

        public AuditEvent(AccessDecision accessDecision, AccessContext accessContext)
        {
            UserName = accessContext.User.Name;
            ZoneName = accessContext.Zone.Name;
            Action = accessContext.Request.Action;
            Timestamp = accessContext.Request.Timestamp;
            FinalDecision = accessDecision.FinalDecision;
            Trace = accessDecision.Trace;
            UserRole = accessContext.User.Role;
            UserClearance = accessContext.User.ClearanceLevel;
            ZoneRequiredClearance = accessContext.Zone.RequiredClearance;
            ExecutionMessage = "";
        }

    }
}
