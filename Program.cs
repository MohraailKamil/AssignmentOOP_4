using SmartTransport;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        List<Vehicle> vehicles = new List<Vehicle>()
            {
                new Car("Toyota", 50),
                new Truck("Volvo", 100),
                new ElectricScooter("Xiaomi", 70)
            };

        Console.WriteLine("--- Starting All Vehicles ---");
        foreach (var v in vehicles) v.Start();

        Console.WriteLine("\n--- Refueling All Vehicles ---");
        foreach (var v in vehicles) v.Refuel(20);

        Console.WriteLine("\n--- Vehicle Status ---");
        foreach (var v in vehicles) v.ShowStatus();

        Console.ReadKey();
    }
}

