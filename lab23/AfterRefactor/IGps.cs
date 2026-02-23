using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab23.AfterRefactor
{
    public interface IGps
    {
        void SetDestination(string destination);
        string GetCurrentLocation();
        string BuildRoute();
    }
}