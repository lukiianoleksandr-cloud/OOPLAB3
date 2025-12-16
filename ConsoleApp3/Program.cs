using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization; // Додали цей простір імен

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        List<Employee> employees = new List<Employee>();

        for (int i = 0; i < n; i++)
        {
            string[] input = Console.ReadLine().Split(' ');
            string name = input[0];
            // Виправлення: використовуємо InvariantCulture для парсингу з крапкою
            decimal salary = decimal.Parse(input[1], CultureInfo.InvariantCulture);
            string position = input[2];
            string department = input[3];

            Employee employee = null;

            if (input.Length == 6)
            {
                employee = new Employee(name, salary, position, department, input[4], int.Parse(input[5]));
            }
            else if (input.Length == 5)
            {
                if (int.TryParse(input[4], out int age))
                {
                    employee = new Employee(name, salary, position, department, "n/a", age);
                }
                else
                {
                    employee = new Employee(name, salary, position, department, input[4], -1);
                }
            }
            else if (input.Length == 4)
            {
                employee = new Employee(name, salary, position, department);
            }

            if (employee != null)
            {
                employees.Add(employee);
            }
        }

        var highestAvgSalaryDepartment = employees
            .GroupBy(e => e.Department)
            .Select(group => new
            {
                Department = group.Key,
                AverageSalary = group.Average(e => e.Salary),
                Employees = group.ToList()
            })
            .OrderByDescending(d => d.AverageSalary)
            .FirstOrDefault();

        if (highestAvgSalaryDepartment != null)
        {
            Console.WriteLine($"Highest Average Salary: {highestAvgSalaryDepartment.Department}");

            var sortedEmployees = highestAvgSalaryDepartment.Employees
                .OrderByDescending(e => e.Salary);

            // Виведення також має використовувати стандартний формат, тому використовуємо :F2
            foreach (var emp in sortedEmployees)
            {
                Console.WriteLine($"{emp.Name} {emp.Salary:F2} {emp.Email} {emp.Age}");
            }
        }
    }
}