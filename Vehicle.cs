using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport
{
    public class Vehicle
    {
        protected string _model;
        protected double _fuel;

        public string Model { get { return _model; } }
        public double Fuel
        {
            get { return _fuel; }
            protected set
            {
                if (value >= 0)
                    _fuel = value;
            }
        }

        public Vehicle(string model, double fuel)
        {
            _model = model;
            Fuel = fuel;
        }

        public virtual void Start()
        {
            Console.WriteLine($"{Model} started.");
        }

        public virtual void Refuel(double amount)
        {
            if (amount > 0)
                Fuel += amount;
        }

        public virtual void ShowStatus()
        {
            Console.WriteLine($"{Model}: {Fuel}L fuel");
        }
    }

}
