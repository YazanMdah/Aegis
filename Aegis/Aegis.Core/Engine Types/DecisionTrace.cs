using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.EngineTypes
{
    public sealed class DecisionTrace
    {
        private readonly List<RuleTraceItem> _items = new();

        public IReadOnlyList<RuleTraceItem> Items => _items;

        public void Add(RuleTraceItem item)
        {
            if(item == null) throw new ArgumentNullException(nameof(item));

            _items.Add(item);
        }
    }
}
