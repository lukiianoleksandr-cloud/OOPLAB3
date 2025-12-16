using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Dictionary<string, Car> cars = new Dictionary<string, Car>();

        for (int i = 0; i < n; i++)
        {
            string[] input = Console.ReadLine().Split(' ');
            string model = input[0];

            double fuelAmount = double.Parse(input[1], CultureInfo.InvariantCulture);
            double fuelConsumption = double.Parse(input[2], CultureInfo.InvariantCulture);

            Car car = new Car(model, fuelAmount, fuelConsumption);
            cars.Add(model, car);
        }

        string command;
        while ((command = Console.ReadLine()) != "End")
        {
            string[] parts = command.Split(' ');

            // parts[0] == "Drive"
            string carModel = parts[1];
            double amountOfKm = double.Parse(parts[2], CultureInfo.InvariantCulture);

            if (cars.ContainsKey(carModel))
            {
                cars[carModel].Drive(amountOfKm);
            }
        }

        foreach (var car in cars.Values)
        {
            Console.WriteLine($"{car.Model} {car.FuelAmount:F2} {car.DistanceTraveled}");
        }
    }
}