using System;

namespace Aegis.Audit
{
    public class ConsoleAuditLogger : IAuditLogger
    {
        public void Log(AuditEvent auditEvent)
        {
            if (auditEvent == null)
                throw new ArgumentNullException(nameof(auditEvent));

            Console.WriteLine("========== ACCESS EVENT ==========");
            Console.WriteLine($"Time: {auditEvent.Timestamp:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine();

            Console.WriteLine("Request:");
            Console.WriteLine($"  User: {auditEvent.UserName}");
            Console.WriteLine($"  Role: {auditEvent.UserRole}");
            Console.WriteLine($"  Action: {auditEvent.Action}");
            Console.WriteLine($"  Zone: {auditEvent.ZoneName}");
            Console.WriteLine();

            Console.WriteLine("Security Context:");
            Console.WriteLine($"  User Clearance: {auditEvent.UserClearance}");
            Console.WriteLine($"  Zone Required Clearance: {auditEvent.ZoneRequiredClearance}");
            Console.WriteLine();

            Console.WriteLine($"Final Decision: {auditEvent.FinalDecision}");
            Console.WriteLine();

            Console.WriteLine("Trace:");
            foreach (var traceItem in auditEvent.Trace.Items)
            {
                if (string.IsNullOrWhiteSpace(traceItem.Reason))
                    Console.WriteLine($"  - {traceItem.RuleName} -> {traceItem.Kind}");
                else
                    Console.WriteLine($"  - {traceItem.RuleName} -> {traceItem.Kind} ({traceItem.Reason})");
            }

            if (!string.IsNullOrWhiteSpace(auditEvent.ExecutionMessage))
            {
                Console.WriteLine();
                Console.WriteLine($"Execution: {auditEvent.ExecutionMessage}");
            }

            Console.WriteLine("==================================");
        }
    }
}