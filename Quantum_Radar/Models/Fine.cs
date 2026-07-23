using System;
using System.Collections.Generic;
using System.Text;

namespace Quantum_Radar.Models
{
    public class Fine
    {
        public string PlateNumber { get; }
        public List<Violation> Violations { get; }
        public decimal TotalAmount
        {
            get
            {
                decimal total = 0;
                foreach (var v in Violations)
                    total += v.Fee;
                return total;
            }
        }

        public Fine(string plateNumber, List<Violation> violations)
        {
            PlateNumber = plateNumber;
            Violations = violations;
        }

        public void Print()
        {
            Console.WriteLine("Traffic fine");
            Console.WriteLine($"for car {PlateNumber}");
            Console.WriteLine($"Total amount: {TotalAmount} EGP");
            Console.WriteLine("Violations:");
            foreach (var v in Violations)
            {
                Console.WriteLine($"- {v.Description} : {v.Fee} EGP");
            }
        }
    }
}
