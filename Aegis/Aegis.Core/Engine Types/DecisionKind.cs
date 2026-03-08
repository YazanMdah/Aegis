using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.EngineTypes
{
    public enum DecisionKind
    {
        None = 0,   // rule skipped / no decision
        Allow = 1,
        DenySoft = 2,
        DenyHard = 3
    }
}
