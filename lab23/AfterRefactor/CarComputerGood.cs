using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab23.AfterRefactor
{
    // DIP: залежить від абстракцій
    // DI: залежності передаються через конструктор
    public class CarComputerGood
    {
        private readonly IEngineControl _engine;
        private readonly IRadio _radio;
        private readonly IGps _gps;

        public CarComputerGood(IEngineControl engine, IRadio radio, IGps gps)
        {
            _engine = engine;
            _radio = radio;
            _gps = gps;
        }

        public void DriveTo(string destination)
        {
            Console.WriteLine("\n[CarComputerGood] DriveTo started...");
            _engine.Start();
            _gps.SetDestination(destination);

            Console.WriteLine($"[CarComputerGood] Location: {_gps.GetCurrentLocation()}");
            Console.WriteLine($"[CarComputerGood] {_gps.BuildRoute()}");
            Console.WriteLine($"[CarComputerGood] RPM: {_engine.GetRpm()}");
        }

        // Окремий сценарій: радіо тільки коли потрібно
        public void PlayRadio(double mhz)
        {
            Console.WriteLine("\n[CarComputerGood] PlayRadio...");
            _radio.On();
            _radio.Tune(mhz);
        }
    }
}