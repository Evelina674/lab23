using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.AfterRefactor
{
    public class RadioTunerRef : IRadio
    {
        public void On() => Console.WriteLine("[Radio] Radio ON");
        public void Off() => Console.WriteLine("[Radio] Radio OFF");
        public void Tune(double mhz) => Console.WriteLine($"[Radio] Tuned to {mhz} MHz");
    }
}