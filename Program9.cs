using System;

class Product
{
    public int ProductID;
    public string Name;
    public double Price;
    public int Quantity;

    public Product(int id, string name, double price, int qty)
    {
        ProductID = id;
        Name = name;
        Price = price;
        Quantity = qty;
    }

    public void AddStock(int amount) => Quantity += amount;

    public void Sell(int amount)
    {
        if (amount > Quantity)
            Console.WriteLine("Not Enough Stock!");
        else Quantity -= amount;
    }

    public virtual void Display()
    {
        Console.WriteLine($"{ProductID} - {Name} - Price:{Price} - Qty:{Quantity}");
    }
}

class DiscountedProduct : Product
{
    public double DiscountPercentage;

    public DiscountedProduct(int id, string name, double price, int qty, double discount)
        : base(id, name, price, qty)
    {
        DiscountPercentage = discount;
    }

    public override void Display()
    {
        double finalPrice = Price - (Price * DiscountPercentage / 100);
        Console.WriteLine($"{ProductID} - {Name} - Price After Discount:{finalPrice} - Qty:{Quantity}");
    }
}

class Program9
{
    static void Main()
    {
        Product p = new Product(1, "Notebook", 50, 100);
        DiscountedProduct dp = new DiscountedProduct(2, "Bag", 1000, 20, 10);

        p.Display();
        dp.Display();
    }
}
