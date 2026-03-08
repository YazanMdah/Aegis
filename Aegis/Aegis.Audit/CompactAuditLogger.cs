using System;
using System.IO;

namespace Aegis.Audit
{
    public class CompactAuditLogger : IAuditLogger
    {
        private readonly string _filePath;

        public CompactAuditLogger(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            _filePath = filePath;
        }

        public void Log(AuditEvent auditEvent)
        {
            if (auditEvent == null)
                throw new ArgumentNullException(nameof(auditEvent));

            string line =
                $"{auditEvent.Timestamp:yyyy-MM-dd HH:mm:ss} | " +
                $"User={auditEvent.UserName} | " +
                $"Role={auditEvent.UserRole} | " +
                $"Action={auditEvent.Action} | " +
                $"Zone={auditEvent.ZoneName} | " +
                $"Decision={auditEvent.FinalDecision}";

            File.AppendAllText(_filePath, line + Environment.NewLine);
        }
    }
}