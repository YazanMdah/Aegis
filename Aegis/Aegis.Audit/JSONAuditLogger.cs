using System;
using System.IO;
using System.Text.Json;

namespace Aegis.Audit
{
    public class JSONAuditLogger : IAuditLogger
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public JSONAuditLogger(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            _filePath = filePath;
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = false
            };
        }

        public void Log(AuditEvent auditEvent)
        {
            if (auditEvent == null)
                throw new ArgumentNullException(nameof(auditEvent));

            string jsonString = JsonSerializer.Serialize(auditEvent, _jsonOptions);
            File.AppendAllText(_filePath, jsonString + Environment.NewLine);
        }
    }
}