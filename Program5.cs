using System;

class Employee
{
    public int EmpID;
    public string Name;
    public double BasicPay;

    public Employee(int id, string name, double pay)
    {
        EmpID = id;
        Name = name;
        BasicPay = pay;
    }

    public virtual double CalculateSalary() => BasicPay;

    public virtual void Display()
    {
        Console.WriteLine($"\nID: {EmpID}, Name: {Name}, Salary: {CalculateSalary()}");
    }
}

class FullTimeEmployee : Employee
{
    public double Allowance;

    public FullTimeEmployee(int id, string name, double pay, double allowance)
        : base(id, name, pay)
    {
        Allowance = allowance;
    }

    public override double CalculateSalary() => BasicPay + Allowance;
}

class PartTimeEmployee : Employee
{
    public int HoursWorked;
    public double PayPerHour;

    public PartTimeEmployee(int id, string name, int hours, double rate)
        : base(id, name, 0)
    {
        HoursWorked = hours;
        PayPerHour = rate;
    }

    public override double CalculateSalary() => HoursWorked * PayPerHour;
}

class Program5
{
    static void Main()
    {
        Employee f = new FullTimeEmployee(1, "Aryan", 20000, 5000);
        Employee p = new PartTimeEmployee(2, "Karan", 40, 200);

        f.Display();
        p.Display();
    }
}
