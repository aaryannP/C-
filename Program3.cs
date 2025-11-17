using System;

class Vehicle
{
    public string Model, Company;
    public double Price;

    public Vehicle(string model, string company, double price)
    {
        Model = model;
        Company = company;
        Price = price;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Model: {Model}, Company: {Company}, Price: {Price}");
    }
}

class Car : Vehicle
{
    public string FuelType;
    public int SeatingCapacity;

    public Car(string model, string company, double price, string fuel, int seat)
        : base(model, company, price)
    {
        FuelType = fuel;
        SeatingCapacity = seat;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("\n[CAR]");
        base.DisplayInfo();
        Console.WriteLine($"Fuel: {FuelType}, Seats: {SeatingCapacity}");
    }
}

class Bike : Vehicle
{
    public double Mileage;

    public Bike(string model, string company, double price, double mileage)
        : base(model, company, price)
    {
        Mileage = mileage;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("\n[BIKE]");
        base.DisplayInfo();
        Console.WriteLine($"Mileage: {Mileage} km/l");
    }
}

class Truck : Vehicle
{
    public int LoadCapacity;

    public Truck(string model, string company, double price, int load)
        : base(model, company, price)
    {
        LoadCapacity = load;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("\n[TRUCK]");
        base.DisplayInfo();
        Console.WriteLine($"Load Capacity: {LoadCapacity} kg");
    }
}

class Program3
{
    static void Main()
    {
        Car car = new Car("Scorpio", "Mahindra", 1500000, "Disel", 5);
        Bike bike = new Bike("FZ", "Yamaha", 95000, 50);
        Truck truck = new Truck("Actros", "Mercedes", 3500000, 15000);

        car.DisplayInfo();
        bike.DisplayInfo();
        truck.DisplayInfo();
    }
}
