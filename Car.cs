using SmartTransport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport
{
    public class Car : Vehicle
    {
        public Car(string model, double fuel) : base(model, fuel) { }

        public override void Start()
        {
            Console.WriteLine($"Car {Model} engine started.");
        }

        public override void Refuel(double amount)
        {
            base.Refuel(amount);
            Console.WriteLine($"Car {Model} refueled successfully. Total fuel: {Fuel}L");
        }
    }
}

