using System;

class Student
{
    public int RollNo;
    public string Name;
    public int[] Marks = new int[3];

    public Student(int roll, string name, int m1, int m2, int m3)
    {
        RollNo = roll;
        Name = name;
        Marks[0] = m1;
        Marks[1] = m2;
        Marks[2] = m3;
    }

    public int CalculateTotal() => Marks[0] + Marks[1] + Marks[2];
    public double CalculateAverage() => CalculateTotal() / 3.0;

    public virtual void DisplayDetails()
    {
        Console.WriteLine($"\nRoll: {RollNo}, Name: {Name}");
        Console.WriteLine($"Total: {CalculateTotal()}, Average: {CalculateAverage()}");
    }
}

class Result : Student
{
    public Result(int r, string n, int a, int b, int c) : base(r, n, a, b, c) { }

    public string Grade()
    {
        double avg = CalculateAverage();
        if (avg >= 80) return "A";
        else if (avg >= 60) return "B";
        else if (avg >= 40) return "C";
        return "Fail";
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("Grade: " + Grade());
    }
}

class Program4
{
    static void Main()
    {
        Student[] s = {
            new Result(1,"Aryan",95,90,93),
            new Result(2,"Jay",55,60,58),
            new Result(3,"MItul",40,45,40)
        };

        foreach (var st in s) st.DisplayDetails();
    }
}
