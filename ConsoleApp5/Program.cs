using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Dictionary<string, Engine> engines = new Dictionary<string, Engine>();

        for (int i = 0; i < n; i++)
        {
            string[] engineData = Console.ReadLine().Split(' ');
            string engineModel = engineData[0];
            int horsePower = int.Parse(engineData[1]);
            double cubicCapacity = double.Parse(engineData[2], CultureInfo.InvariantCulture);

            Engine engine = null;

            if (engineData.Length == 4)
            {
                engine = new Engine(engineModel, horsePower, cubicCapacity, engineData[3]);
            }
            else
            {
                engine = new Engine(engineModel, horsePower, cubicCapacity);
            }
            engines.Add(engineModel, engine);
        }

        int m = int.Parse(Console.ReadLine());
        List<Car> cars = new List<Car>();

        for (int i = 0; i < m; i++)
        {
            string[] carData = Console.ReadLine().Split(' ');

            string make = carData[0];
            string engineModel = carData[1];
            Engine currentEngine = engines[engineModel];

            int weight = -1;
            string color = "n/a";

            if (carData.Length >= 3)
            {
                if (int.TryParse(carData[2], out int tempWeight))
                {
                    weight = tempWeight;
                }
                else
                {
                    color = carData[2];
                }
            }

            if (carData.Length == 4)
            {
                if (weight != -1)
                {
                    color = carData[3];
                }
                else
                {
                    weight = int.Parse(carData[3]);
                }
            }

            Car car = new Car(make, currentEngine, weight, color);
            cars.Add(car);
        }

        foreach (var car in cars)
        {
            string weightOutput = car.Weight == -1 ? "n/a" : car.Weight.ToString();
            string colorOutput = car.Color;

            Console.WriteLine($"{car.Make}:");
            Console.WriteLine($"  {car.Engine.Model}:");
            Console.WriteLine($"    Power: {car.Engine.HorsePower}");
            Console.WriteLine($"    Displacement: {car.Engine.CubicCapacity:F0}");
            Console.WriteLine($"    Efficiency: {car.Engine.Efficiency}");
            Console.WriteLine($"  Weight: {weightOutput}");
            Console.WriteLine($"  Color: {colorOutput}");
        }
    }
}