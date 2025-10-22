using SmartTransport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport
{
    public class Truck : Vehicle
    {
        private double _cargoWeight;

        public Truck(string model, double fuel) : base(model, fuel)
        {
            _cargoWeight = 0;
        }

        public void LoadCargo(double weight)
        {
            if (weight > 0)
                _cargoWeight += weight;
        }

        public override void Start()
        {
            Console.WriteLine($"Truck {Model} warming up... ready for heavy load.");
        }

        public override void Refuel(double amount)
        {
            if (amount > 0)
                Fuel += amount / 2;
            Console.WriteLine($"Truck {Model} refueled slowly. Added {amount / 2}L. Total fuel: {Fuel}L");
        }

        public override void ShowStatus()
        {
            Console.WriteLine($"Truck {Model}: {Fuel}L fuel, Cargo: {_cargoWeight}kg");
        }
    }
}
