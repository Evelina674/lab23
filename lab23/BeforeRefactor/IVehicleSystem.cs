using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab23.BeforeRefactor
{
    // Порушення ISP: один інтерфейс містить занадто багато методів
    public interface IVehicleSystem
    {
        // Engine
        void StartEngine();
        void StopEngine();
        int GetRpm();

        // Radio
        void PowerOnRadio();
        void PowerOffRadio();
        void SetStation(double mhz);

        // GPS
        void SetDestination(string destination);
        string GetCurrentLocation();
        string BuildRoute();
    }
}
