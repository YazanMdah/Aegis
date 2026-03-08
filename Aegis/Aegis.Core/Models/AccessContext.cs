using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.Models
{
    public class AccessContext
    {
        public User User { get; }
        public Zone Zone { get; }
        public AccessRequest Request { get; }

        public AccessContext(User user, Zone zone, AccessRequest request)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (zone == null) throw new ArgumentNullException(nameof(zone));
            if (request == null) throw new ArgumentNullException(nameof(request));

            User = user;
            Zone = zone;
            Request = request;
        }
    }
}
