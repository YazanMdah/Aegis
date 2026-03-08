using System;
using System.IO;
using System.Text;

namespace Aegis.Audit
{
    public class FileAuditLogger : IAuditLogger
    {
        private readonly string _filePath;

        public FileAuditLogger(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            _filePath = filePath;
        }

        public void Log(AuditEvent auditEvent)
        {
            if (auditEvent == null)
                throw new ArgumentNullException(nameof(auditEvent));

            var sb = new StringBuilder();

            sb.AppendLine("========== ACCESS EVENT ==========");
            sb.AppendLine($"Time: {auditEvent.Timestamp:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();

            sb.AppendLine("Request:");
            sb.AppendLine($"  User: {auditEvent.UserName}");
            sb.AppendLine($"  Role: {auditEvent.UserRole}");
            sb.AppendLine($"  Action: {auditEvent.Action}");
            sb.AppendLine($"  Zone: {auditEvent.ZoneName}");
            sb.AppendLine();

            sb.AppendLine("Security Context:");
            sb.AppendLine($"  User Clearance: {auditEvent.UserClearance}");
            sb.AppendLine($"  Zone Required Clearance: {auditEvent.ZoneRequiredClearance}");
            sb.AppendLine();

            sb.AppendLine($"Final Decision: {auditEvent.FinalDecision}");
            sb.AppendLine();

            sb.AppendLine("Trace:");
            foreach (var traceItem in auditEvent.Trace.Items)
            {
                if (string.IsNullOrWhiteSpace(traceItem.Reason))
                    sb.AppendLine($"  - {traceItem.RuleName} -> {traceItem.Kind}");
                else
                    sb.AppendLine($"  - {traceItem.RuleName} -> {traceItem.Kind} ({traceItem.Reason})");
            }

            if (!string.IsNullOrWhiteSpace(auditEvent.ExecutionMessage))
            {
                sb.AppendLine();
                sb.AppendLine($"Execution: {auditEvent.ExecutionMessage}");
            }

            sb.AppendLine("==================================");
            sb.AppendLine();

            File.AppendAllText(_filePath, sb.ToString());
        }
    }
}