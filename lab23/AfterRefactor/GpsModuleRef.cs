using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.AfterRefactor
{
    public class GpsModuleRef : IGps
    {
        private string _destination = "Unknown";

        public void SetDestination(string destination)
        {
            _destination = destination;
            Console.WriteLine($"[GPS] Destination set: {_destination}");
        }

        public string GetCurrentLocation()
        {
            return "Rivne, UA";
        }

        public string BuildRoute()
        {
            return $"Route: {GetCurrentLocation()} -> {_destination}";
        }
    }
}