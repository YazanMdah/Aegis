using Aegis.Core.Models;
using Aegis.Core.EngineTypes;
using Aegis.Core.Services;
using Aegis.Rules;
using Aegis.Audit;


namespace Aegis.Cli
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var users = CreateUsers();
            var zones = CreateZones();
            var rules = CreateRules();

            var engine = new RuleEngine(rules);

            var logger = CreateCompositeLogger();

            var resolver = new ContextResolver(users, zones);

            var simulationRunner = new SimulationRunner(users, zones, resolver, engine, logger);

            simulationRunner.RunRandomSimulation(200);
        }

        private static List<User> CreateUsers()
        {
            List<User> users = new List<User>();
            users.Add(new(1, "Alice", 5, Role.Employee));
            users.Add(new(2, "Roy", 4, Role.Employee));
            users.Add(new(3, "Yazan", 10, Role.CEO));
            users.Add(new(4, "Ben", 9, Role.SecurityManager));
            users.Add(new(5, "Shon", 2, Role.Employee));
            users.Add(new(6, "Zoey", 6, Role.ProductManager));

            return users;
        }

        private static List<Zone> CreateZones()
        {
            List<Zone> zones = new List<Zone>();
            zones.Add(new(1, "Office", 10, 2, false, 8, 18));
            zones.Add(new(2, "Vault", 2, 9));
            zones.Add(new(3, "Server Room", 4, 6, true));
            zones.Add(new(4, "Meeting Hall", 25));


            return zones;
        }
        private static List<IAccessRule> CreateRules()
        {
            List<IAccessRule> rules = new List<IAccessRule>();
            rules.Add(new ClearanceRule());
            rules.Add(new CEOOverrideRule());
            rules.Add(new EmergencyLockdownRule());
            rules.Add(new TimeWindowRule());

            return rules;
        }
        private static IAuditLogger CreateCompositeLogger()
        {
            string path = Path.Combine(AppContext.BaseDirectory, @"..\..\..\logs");

            return new CompositeAuditLogger(new List<IAuditLogger>{
                new ConsoleAuditLogger(),
                new FileAuditLogger(Path.Combine(path,"logger.log")),
                new JSONAuditLogger(Path.Combine(path,"logger.json")),
            new CompactAuditLogger(Path.Combine(path,"compact_logger.log"))});
        }

        //code for manual scenarios - for demo purposes
        private static List<AccessRequest> CreateScenarioRequests()
        {
            DateTime today = DateTime.Today;
            List<AccessRequest> accessRequests = new();

            accessRequests.Add(new(1, 2, ActionType.Enter, DateTime.Now));
            accessRequests.Add(new(3, 1, ActionType.Enter, new DateTime(today.Year, today.Month, today.Day, 2, 0, 0)));
            accessRequests.Add(new(4, 3, ActionType.Enter, DateTime.Now));

            return accessRequests;
        }

        private static void RunScenario(AccessRequest req, ContextResolver resolver, IAuditLogger logger, RuleEngine engine)
        {
            var accessContext = resolver.Resolve(req);
            var accessDecision = engine.Evaluate(accessContext);
            AuditEvent auditEvent = new(accessDecision, accessContext);
            logger.Log(auditEvent);
        }

    }
}
