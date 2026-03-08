using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Audit
{
    public interface IAuditLogger
    {
        void Log(AuditEvent auditEvent);
    }
}
