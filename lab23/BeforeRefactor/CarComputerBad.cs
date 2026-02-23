using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.BeforeRefactor
{
    // Порушення DIP: напряму створює залежності
    // Порушення ISP: використовує "товстий" інтерфейс
    public class CarComputerBad : IVehicleSystem
    {
        private readonly EngineUnit _engine = new EngineUnit();
        private readonly RadioTuner _radio = new RadioTuner();
        private readonly GpsModule _gps = new GpsModule();

        // Engine
        public void StartEngine() => _engine.Start();
        public void StopEngine() => _engine.Stop();
        public int GetRpm() => _engine.ReadRpm();

        // Radio
        public void PowerOnRadio() => _radio.On();
        public void PowerOffRadio() => _radio.Off();
        public void SetStation(double mhz) => _radio.Tune(mhz);

        // GPS
        public void SetDestination(string destination) => _gps.SetDestination(destination);
        public string GetCurrentLocation() => _gps.GetLocation();
        public string BuildRoute() => _gps.RouteToDestination();

        // Демонстрація роботи
        public void DriveTo(string destination)
        {
            Console.WriteLine("\n[CarComputerBad] DriveTo started...");
            StartEngine();
            SetDestination(destination);

            Console.WriteLine($"[CarComputerBad] Location: {GetCurrentLocation()}");
            Console.WriteLine($"[CarComputerBad] {BuildRoute()}");
            Console.WriteLine($"[CarComputerBad] RPM: {GetRpm()}");
        }
    }
}
