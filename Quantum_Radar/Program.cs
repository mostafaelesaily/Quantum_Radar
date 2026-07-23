
using Quantum_Radar.Models;
using Quantum_Radar.Rules.Base;
using Quantum_Radar.Rules.Main;
namespace Quantum_Radar
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var rules = new List<IRule>
            {
                new SeatbeltRule(100),
                new SpeedLimitRule(CarType.Private, 80, 300),
                new SpeedLimitRule(CarType.Truck, 60, 300),
                new SpeedLimitRule(CarType.Bus, 70, 300)
            };

            var radar = new QuRadar(rules);

            var observations = new List<Observation>
            {
                new Observation("ABC1234", DateTime.Now, CarType.Private, 94, false),
                new Observation("XYZ777", DateTime.Now, CarType.Truck, 55, true),
                new Observation("TRK900", DateTime.Now, CarType.Truck, 75, true),
                new Observation("BUS111", DateTime.Now, CarType.Bus, 65, false)
            };

            foreach (var obs in observations)
            {
                var fine = radar.ProcessObservation(obs);
                if (fine != null)
                {
                    fine.Print();
                    Console.WriteLine();
                }
            }

            Console.WriteLine("All Possible Fines:");
            foreach (var entry in radar.GetAllPossibleFines())
            {
                Console.WriteLine($"{entry.Key} : {entry.Value} EGP");
            }

            Console.WriteLine();
            Console.WriteLine("Violation Counts:");
            foreach (var entry in radar.GetViolationCounts())
            {
                Console.WriteLine($"{entry.Key} : {entry.Value}");
            }
        }
    }
}