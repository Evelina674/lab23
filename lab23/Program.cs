using System;
using lab23.BeforeRefactor;
using lab23.AfterRefactor;

namespace lab23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== LAB23: ISP + DIP + DI (Before/After) ===");

            // BEFORE: порушення ISP та DIP
            Console.WriteLine("\n--- BEFORE REFACTOR (violates ISP & DIP) ---");
            var bad = new CarComputerBad();
            bad.DriveTo("Kyiv");

            // AFTER: ISP + DIP + DI
            Console.WriteLine("\n--- AFTER REFACTOR (ISP + DIP + DI) ---");
            IEngineControl engine = new EngineUnitRef();
            IRadio radio = new RadioTunerRef();
            IGps gps = new GpsModuleRef();

            var good = new CarComputerGood(engine, radio, gps);
            good.DriveTo("Kyiv");
            good.PlayRadio(101.1);

            Console.WriteLine("\nDone. Press any key...");
            Console.ReadKey();
        }
    }
}
