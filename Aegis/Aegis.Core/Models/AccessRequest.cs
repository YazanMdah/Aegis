using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.Models
{
    public class AccessRequest
    {
        public int UserId { get; }
        public int ZoneId { get; }
        public ActionType Action { get; }
        public DateTime Timestamp { get; }

        public AccessRequest(int userId, int zoneId, ActionType action, DateTime timestamp)
        {
            UserId = userId;
            ZoneId = zoneId;
            Action = action;
            Timestamp = timestamp;
        }
    }
}
