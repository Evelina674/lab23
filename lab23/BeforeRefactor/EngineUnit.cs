using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.BeforeRefactor
{
    public class EngineUnit
    {
        public void Start() => Console.WriteLine("[EngineUnit] Engine started");
        public void Stop() => Console.WriteLine("[EngineUnit] Engine stopped");
        public int ReadRpm() => 850;
    }
}
