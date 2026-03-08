using Aegis.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.EngineTypes
{
    public interface IAccessRule
    {
        public string Name { get; }
        public int Priority { get; }// higher = evaluated first 0-100


        RuleOutcome Evaluate(AccessContext context);

    }
}
