using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aegis.Core.Models;

namespace Aegis.Core.Services
{
    public class ContextResolver
    {
        private readonly List<User> _users;
        private readonly List<Zone> _zones;

        public ContextResolver(List<User> users, List<Zone> zones)
        {
            if (users == null) throw new ArgumentNullException(nameof(users));
            if (zones == null) throw new ArgumentNullException(nameof(zones));

            _users = users;
            _zones = zones;
        }
        public AccessContext Resolve(AccessRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            User? user = _users.FirstOrDefault(u => u.UserId == request.UserId);
            if (user == null) throw new InvalidOperationException("User not found");

            Zone? zone = _zones.FirstOrDefault(z => z.ZoneId == request.ZoneId);
            if (zone == null) throw new InvalidOperationException("Zone not found");


            return new AccessContext(user, zone, request);
        }
    }
}
