using System;
using System.Collections.Generic;

// 1️⃣ کپسوله‌سازی (Encapsulation)
public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }

    public Product(int id, string name, decimal price)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        Id = id;
        Name = name;
        Price = price;
    }
}

// 2️⃣ کپسوله‌سازی + انتزاع (Abstraction)
public class Customer
{
    public int Id { get; private set; }
    public string FullName { get; private set; }

    public Customer(int id, string fullName)
    {
        Id = id;
        FullName = fullName;
    }
}

// 3️⃣ آیتم‌های سفارش
public class OrderItem
{
    public Product Product { get; private set; }
    public int Quantity { get; private set; }

    public OrderItem(Product product, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        Product = product;
        Quantity = quantity;
    }

    public decimal GetTotal() => Product.Price * Quantity;
}

// 4️⃣ چندریختی (Polymorphism)
public abstract class Discount
{
    public abstract decimal ApplyDiscount(decimal totalAmount);
}

public class PercentageDiscount : Discount
{
    private readonly decimal _percent;

    public PercentageDiscount(decimal percent)
    {
        _percent = percent;
    }

    public override decimal ApplyDiscount(decimal totalAmount)
    {
        return totalAmount - (totalAmount * _percent / 100);
    }
}

public class FixedDiscount : Discount
{
    private readonly decimal _amount;

    public FixedDiscount(decimal amount)
    {
        _amount = amount;
    }

    public override decimal ApplyDiscount(decimal totalAmount)
    {
        return totalAmount - _amount;
    }
}

// 5️⃣ سفارش اصلی (Order)
public class Order
{
    public int Id { get; private set; }
    public Customer Customer { get; private set; }
    private List<OrderItem> _items = new List<OrderItem>();
    private Discount? _discount;

    public Order(int id, Customer customer)
    {
        Id = id;
        Customer = customer;
    }

    public void AddItem(Product product, int quantity)
    {
        _items.Add(new OrderItem(product, quantity));
    }

    public void ApplyDiscount(Discount discount)
    {
        _discount = discount;
    }

    public decimal GetTotal()
    {
        decimal total = 0;
        foreach (var item in _items)
            total += item.GetTotal();

        if (_discount != null)
            total = _discount.ApplyDiscount(total);

        return total;
    }

    public void PrintInvoice()
    {
        Console.WriteLine($"Invoice for {Customer.FullName}");
        Console.WriteLine("----------------------------");
        foreach (var item in _items)
        {
            Console.WriteLine($"{item.Product.Name} x{item.Quantity} = {item.GetTotal():C}");
        }
        Console.WriteLine("----------------------------");
        Console.WriteLine($"Total after discount: {GetTotal():C}");
    }
}

// 🧪 اجرای برنامه
public class Program
{
    public static void Main()
    {
        var p1 = new Product(1, "Laptop", 30000);
        var p2 = new Product(2, "Mouse", 500);
        var customer = new Customer(1, "Pouya Hadinejad");

        var order = new Order(1001, customer);
        order.AddItem(p1, 2);
        order.AddItem(p2, 2);

        // اعمال تخفیف چندریختی
        order.ApplyDiscount(new PercentageDiscount(10));

        order.PrintInvoice();
    }
}
