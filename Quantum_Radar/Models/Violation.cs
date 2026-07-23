using System;
using System.Collections.Generic;
using System.Text;

namespace Quantum_Radar.Models
{
    public class Violation
    {
        public string RuleName { get; }
        public string Description { get; }
        public decimal Fee { get; }

        public Violation(string ruleName, string description, decimal fee)
        {
            RuleName = ruleName;
            Description = description;
            Fee = fee;
        }
    }
}
