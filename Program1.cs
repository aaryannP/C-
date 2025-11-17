using System;

class Employee
{
    public int EmpID;
    public string Name;
    public double Salary;

    public Employee(int empID, string name, double salary)
    {
        EmpID = empID;
        Name = name;
        Salary = salary;
    }

    public virtual double CalculateBonus()
    {
        return Salary * 0.10; // 10% bonus
    }

    public virtual void DisplayDetails()
    {
        Console.WriteLine("Employee ID: " + EmpID);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Salary: " + Salary);
        Console.WriteLine("Bonus: " + CalculateBonus());
        Console.WriteLine("----------------------------------");
    }
}

class Manager : Employee
{
    public string DepartmentName;

    public Manager(int empID, string name, double salary, string dept)
        : base(empID, name, salary)
    {
        DepartmentName = dept;
    }

    public override double CalculateBonus()
    {
        return Salary * 0.20; 
    }

    public override void DisplayDetails()
    {
        Console.WriteLine("Manager ID: " + EmpID);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Department: " + DepartmentName);
        Console.WriteLine("Salary: " + Salary);
        Console.WriteLine("Bonus: " + CalculateBonus());
        Console.WriteLine("----------------------------------");
    }
}

class Program1
{
    static void Main(string[] args)
    {
        Employee[] employees = new Employee[]
        {
            new Employee(101, "Aryan", 30000),
            new Employee(102, "Jay", 28000),
            new Manager(201, "Heena", 50000, "IT"),
            new Manager(202, "Princy", 55000, "HR")
        };

        foreach (Employee emp in employees)
        {
            emp.DisplayDetails();
        }

        Console.ReadLine();
    }
}
