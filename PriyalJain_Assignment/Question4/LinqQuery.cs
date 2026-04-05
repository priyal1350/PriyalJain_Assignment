using System;
using System.Linq;
using System.Collections.Generic;

class Employee
{
    public int Id;
    public string Name;
    public double Salary;
}

class LinqExample
{
    static void Main()
    {
        List<Employee> list = new List<Employee>()
        {
            new Employee { Id = 1, Name = "Anshi", Salary = 40000 },
            new Employee { Id = 2, Name = "Shail", Salary = 60000 },
            new Employee { Id = 3, Name = "Priyal", Salary = 70000 }
        };

        var result = list.Where(e => e.Salary > 50000);

        foreach (var emp in result)
        {
            Console.WriteLine(emp.Name);
        }
    }
}