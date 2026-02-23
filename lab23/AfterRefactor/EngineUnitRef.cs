using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.AfterRefactor
{
    public class EngineUnitRef : IEngineControl
    {
        public void Start() => Console.WriteLine("[Engine] Engine started");
        public void Stop() => Console.WriteLine("[Engine] Engine stopped");
        public int GetRpm() => 900;
    }
}
