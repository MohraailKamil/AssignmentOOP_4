using SmartTransport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport
{
    public class ElectricScooter : Vehicle
    {
        private int _batteryLevel;

        public ElectricScooter(string model, double batteryLevel) : base(model, 0)
        {
            _batteryLevel = (int)Math.Clamp(batteryLevel, 0, 100);
        }

        public override void Start()
        {
            Console.WriteLine($"Scooter {Model} powered ON silently.");
        }

        public override void Refuel(double amount)
        {
            _batteryLevel = Math.Min(100, _batteryLevel + (int)amount);
            Console.WriteLine($"Scooter {Model} charged. Battery at {_batteryLevel}%.");
        }

        public override void ShowStatus()
        {
            Console.WriteLine($"Scooter {Model}: {_batteryLevel}% battery");
        }
    }
}
