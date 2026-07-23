using Quantum_Radar.Models;
using Quantum_Radar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quantum_Radar.Rules.Main
{
    public class SeatbeltRule : IRule
    {
        private readonly decimal _fee;

        public string Name => "Seatbelt";

        public SeatbeltRule(decimal fee)
        {
            _fee = fee;
        }

        public Violation Evaluate(Observation observation)
        {
            if (observation.SeatbeltFastened)
                return null;

            return new Violation(Name, "Seatbelt not fastned", _fee);
        }
    }
}
