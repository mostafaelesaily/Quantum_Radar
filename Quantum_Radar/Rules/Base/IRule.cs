using Quantum_Radar.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quantum_Radar.Rules.Base
{
    public interface IRule
    {
        string Name { get; }
        Violation Evaluate(Observation observation);
    }
}
