using System;
using System.Collections.Generic;
using System.Text;

namespace Quantum_Radar.Models
{
    public class Observation
    {
        public string PlateNumber { get; }
        public DateTime Date { get; }
        public CarType CarType { get; }
        public int Speed { get; }
        public bool SeatbeltFastened { get; }

        public Observation(string plateNumber, DateTime date, CarType carType,
            int speed, bool seatbeltFastened)
        {
            PlateNumber = plateNumber;
            Date = date;
            CarType = carType;
            Speed = speed;
            SeatbeltFastened = seatbeltFastened;
        }
    }
}
