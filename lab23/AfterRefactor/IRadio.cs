using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab23.AfterRefactor
{
    public interface IRadio
    {
        void On();
        void Off();
        void Tune(double mhz);
    }
}
