using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.BeforeRefactor
{
    public class GpsModule
    {
        private string _destination = "Unknown";

        public void SetDestination(string destination)
        {
            _destination = destination;
            Console.WriteLine($"[GpsModule] Destination set: {_destination}");
        }

        public string GetLocation()
        {
            return "Rivne, UA";
        }

        public string RouteToDestination()
        {
            return $"Route: {GetLocation()} -> {_destination}";
        }
    }
}
