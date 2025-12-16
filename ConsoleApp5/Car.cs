using System;

public class Car
{
    private const int DefaultWeight = -1;
    private const string DefaultColor = "n/a";

    public string Make { get; set; }
    public Engine Engine { get; set; }
    public int Weight { get; set; }
    public string Color { get; set; }

    public Car(string make, Engine engine) : this(make, engine, DefaultWeight, DefaultColor)
    {
    }

    public Car(string make, Engine engine, int weight, string color)
    {
        this.Make = make;
        this.Engine = engine;
        this.Weight = weight;
        this.Color = color;
    }
}