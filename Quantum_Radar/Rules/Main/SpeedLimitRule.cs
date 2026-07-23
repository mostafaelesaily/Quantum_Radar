using Quantum_Radar.Models;
using Quantum_Radar.Rules.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quantum_Radar.Rules.Main
{
    public class SpeedLimitRule : IRule
    {
        private readonly CarType _carType;
        private readonly int _maxSpeed;
        private readonly decimal _fee;

        public string Name => $"SpeedLimit_{_carType}";

        public SpeedLimitRule(CarType carType, int maxSpeed, decimal fee)
        {
            _carType = carType;
            _maxSpeed = maxSpeed;
            _fee = fee;
        }

        public Violation Evaluate(Observation observation)
        {
            if (observation.CarType != _carType)
                return null;

            if (observation.Speed <= _maxSpeed)
                return null;

            return new Violation(
                Name,
                $"speed of {observation.Speed} exceeded max allowed {_maxSpeed}",
                _fee);
        }
    }
}
