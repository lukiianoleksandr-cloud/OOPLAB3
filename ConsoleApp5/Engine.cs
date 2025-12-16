using System;

public class Engine
{
    private const string DefaultEfficiency = "n/a";

    public string Model { get; set; }
    public int HorsePower { get; set; }
    public double CubicCapacity { get; set; }
    public string Efficiency { get; set; }

    public Engine(string model, int horsePower, double cubicCapacity)
        : this(model, horsePower, cubicCapacity, DefaultEfficiency)
    {
    }

    public Engine(string model, int horsePower, double cubicCapacity, string efficiency)
    {
        this.Model = model;
        this.HorsePower = horsePower;
        this.CubicCapacity = cubicCapacity;
        this.Efficiency = efficiency;
    }
}