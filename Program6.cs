using System;

class Product
{
    public int ProductID;
    public string Name;
    public double Price;

    public Product(int id, string name, double price)
    {
        ProductID = id;
        Name = name;
        Price = price;
    }

    public virtual void ShowProductInfo()
    {
        Console.WriteLine($"{ProductID} - {Name} - {Price}");
    }
}

class Electronics : Product
{
    public string Brand;
    public int Warranty;

    public Electronics(int id, string name, double price, string brand, int warranty)
        : base(id, name, price)
    {
        Brand = brand;
        Warranty = warranty;
    }

    public override void ShowProductInfo()
    {
        Console.WriteLine($"\n[Electronics]\nID:{ProductID}, Name:{Name}, Brand:{Brand}, Warranty:{Warranty} yrs, Price:{Price}");
    }
}

class Furniture : Product
{
    public string Material;
    public double Weight;

    public Furniture(int id, string name, double price, string material, double weight)
        : base(id, name, price)
    {
        Material = material;
        Weight = weight;
    }

    public override void ShowProductInfo()
    {
        Console.WriteLine($"\n[Furniture]\nID:{ProductID}, Name:{Name}, Material:{Material}, Weight:{Weight}, Price:{Price}");
    }
}

class FoodItem : Product
{
    public string ExpiryDate;
    public bool IsPerishable;

    public FoodItem(int id, string name, double price, string expiry, bool perish)
        : base(id, name, price)
    {
        ExpiryDate = expiry;
        IsPerishable = perish;
    }

    public override void ShowProductInfo()
    {
        Console.WriteLine($"\n[Food Item]\nID:{ProductID}, Name:{Name}, Expiry:{ExpiryDate}, Perishable:{IsPerishable}, Price:{Price}");
    }
}

class Program6
{
    static void Main()
    {
        new Electronics(1,"Laptop",55000,"HP",2).ShowProductInfo();
        new Furniture(2,"Chair",1500,"Wood",5).ShowProductInfo();
        new FoodItem(3,"Milk",40,"2025-03-15",true).ShowProductInfo();
    }
}
