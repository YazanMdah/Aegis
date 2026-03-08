using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Audit
{
    public class CompositeAuditLogger:IAuditLogger
    {
        private readonly List<IAuditLogger> _loggers;
        public CompositeAuditLogger(List<IAuditLogger> loggers)
        {
            if(loggers == null) throw new ArgumentNullException(nameof(loggers));

            _loggers = new(loggers);
        }
        public void Log(AuditEvent auditEvent)
        {
            foreach (var logger in _loggers)
            {
                logger.Log(auditEvent);
            }
        }
    }
}
