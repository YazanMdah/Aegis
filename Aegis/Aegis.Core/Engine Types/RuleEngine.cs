using Aegis.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.EngineTypes
{
    public sealed class RuleEngine
    {
        private readonly List<IAccessRule> _rules = new();

        public RuleEngine(List<IAccessRule> rules)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            foreach (var rule in rules)
            {
                if (rule == null) throw new ArgumentNullException(nameof(rule));
                _rules.Add(rule);
            }
            Sort();
        }
        public void AddRule(IAccessRule rule)
        {
            if (rule == null) throw new ArgumentNullException(nameof(rule));
            _rules.Add(rule);
            Sort();
        }
        public AccessDecision Evaluate(AccessContext context)
        {
            //checking edge cases
            if (_rules.Count == 0) return new AccessDecision(Decision.Deny,new DecisionTrace());
            if (context == null) throw new ArgumentNullException(nameof(context));

            //tracking flags
            bool hasAllow = false;
            bool hasSoftDeny = false;

            //creating trace
            var trace = new DecisionTrace();

            foreach (var rule in _rules)
            {
                var outcome = rule.Evaluate(context);
                if (outcome == null) throw new InvalidOperationException($"Rule {rule.Name} returned null outcome."); 

                //adding trace for each rule
                var ruleTraceItem = new RuleTraceItem(rule.Name, rule.Priority, outcome.Kind, outcome.Reason);
                trace.Add(ruleTraceItem);

                switch (outcome.Kind)
                {
                    case DecisionKind.None: break;
                    case DecisionKind.Allow: hasAllow = true; break;
                    case DecisionKind.DenySoft: hasSoftDeny = true; break;
                    case DecisionKind.DenyHard:
                    {
                        return new(Decision.Deny, trace);
                    }
                }
            }

            if (hasAllow)
                return new(Decision.Allow, trace);
            if (hasSoftDeny)
                return new AccessDecision(Decision.Deny, trace);
            return new(Decision.Deny, trace); // default deny

        }

        private void Sort()
        {
            _rules.Sort((left, right) => right.Priority.CompareTo(left.Priority));
        }
    }
}
