using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.BeforeRefactor
{
    public class RadioTuner
    {
        public void On() => Console.WriteLine("[RadioTuner] Radio ON");
        public void Off() => Console.WriteLine("[RadioTuner] Radio OFF");
        public void Tune(double mhz) => Console.WriteLine($"[RadioTuner] Tuned to {mhz} MHz");
    }
}