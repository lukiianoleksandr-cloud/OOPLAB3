using System;

public class Employee
{
    private const string DefaultEmail = "n/a";
    private const int DefaultAge = -1;

    public string Name { get; set; }
    public decimal Salary { get; set; }
    public string Position { get; set; }
    public string Department { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }

    public Employee(string name, decimal salary, string position, string department)
        : this(name, salary, position, department, DefaultEmail, DefaultAge)
    {
    }

    public Employee(string name, decimal salary, string position, string department, string email, int age)
    {
        this.Name = name;
        this.Salary = salary;
        this.Position = position;
        this.Department = department;
        this.Email = email;
        this.Age = age;
    }
}