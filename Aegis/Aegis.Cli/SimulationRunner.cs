using Aegis.Core.Models;
using Aegis.Core.EngineTypes;
using Aegis.Core.Services;
using Aegis.Audit;

namespace Aegis.Cli
{
    internal class SimulationRunner
    {
        private readonly List<User> _users;
        private readonly List<Zone> _zones;
        private readonly ContextResolver _resolver;
        private readonly RuleEngine _engine;
        private readonly IAuditLogger _logger;

        public SimulationRunner(List<User> users,
            List<Zone> zones,
            ContextResolver resolver,
            RuleEngine engine,
            IAuditLogger logger)
        {
            if (users == null) throw new ArgumentNullException(nameof(users));
            if (zones == null) throw new ArgumentNullException(nameof(zones));
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            if (engine == null) throw new ArgumentNullException(nameof(engine));
            if (logger == null) throw new ArgumentNullException(nameof(logger));
            _users = users;
            _zones = zones;
            _resolver = resolver;
            _engine = engine;
            _logger = logger;
        }

        public void RunRandomSimulation(int count)
        {
            var random = new Random();
            var denyPerZone = new int[_zones.Count];
            int denyCount = 0;
            int allowCount = 0;
            for (int i = 0; i < count; i++)
            {
                var accessContext = GenerateRandomContext(random);
                var accessDecision = _engine.Evaluate(accessContext);
                AuditEvent auditEvent = new(accessDecision, accessContext);
                _logger.Log(auditEvent);

                if (accessDecision.FinalDecision == Decision.Deny)
                {
                    denyCount++;
                    int zoneIndex = _zones.IndexOf(accessContext.Zone);
                    denyPerZone[zoneIndex]++;
                }
                else allowCount++;
            }
            int indexOfMostDeniedZone = FindIndexOfMostDeniedZone(denyPerZone);
            LogSimulationSummary(count,
                denyCount,
                allowCount,
                _zones[indexOfMostDeniedZone],
                denyPerZone[indexOfMostDeniedZone]);
        }

        private AccessContext GenerateRandomContext(Random random)
        {
            var user = _users[random.Next(_users.Count)];
            var zone = _zones[random.Next(_zones.Count)];
            var action = ActionType.Enter;
            var timestamp = GenerateRandomTimestamp(random);
            var req = new AccessRequest(user.UserId, zone.ZoneId, action, timestamp);
            return _resolver.Resolve(req);
        }

        private DateTime GenerateRandomTimestamp(Random random)
        {
            DateTime today = DateTime.Today;
            int hour = random.Next(0, 24);
            int min = random.Next(0, 60);
            int sec = random.Next(0, 60);

            return new DateTime(today.Year, today.Month, today.Day, hour, min, sec);
        }

        private void LogSimulationSummary(int totalRequests, int denials, int allow, Zone mostDeniedZone, int maxDenyPerZone)
        {
            Console.WriteLine("Simulation Summary\n" +
                "------------------\n" +
                $"Total requests: {totalRequests}\n" +
                $"Allowed: {allow}\n" +
                $"Denied: {denials}\n" +
                $"Most denied zone: {mostDeniedZone.Name} with {maxDenyPerZone} denials\n");
        }
        private int FindIndexOfMostDeniedZone(int[] denyPerZone)
        {
            int max = 0;
            int maxIndex = 0;
            for (int i = 0; i < denyPerZone.Length; i++)
            {
                if (denyPerZone[i] > max)
                {
                    max = denyPerZone[i];
                    maxIndex = i;
                }
            }
            return maxIndex;
        }

    }
}
