//00 
public class Invoice
{
    public int Id { get; set; }
    public List<Item> Items { get; set; }
    public double TaxRate { get; set; }
}

public class InvoiceCalculator
{
    public double CalculateTotal(Invoice invoice)
    {
        double subTotal = 0;
        foreach (var item in invoice.Items)
        {
            subTotal += item.Price;
        }
        return subTotal + (subTotal * invoice.TaxRate);
    }
}

public class InvoiceRepository
{
    public void SaveToDatabase(Invoice invoice)
    {
        return; //0
    }
}

//01 
public enum CustomerType
{
    Regular,
    Silver,
    Gold
}
public interface IDiscountStrategy
{
    double ApplyDiscount(double amount);
}

public class RegularDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double amount) => amount;
}

public class SilverDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double amount) => amount * 0.9; // 10%
}

public class GoldDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double amount) => amount * 0.8; // 20%
}

public class DiscountCalculator
{
    private readonly Dictionary<CustomerType, IDiscountStrategy> _strategies;

    public DiscountCalculator()
    {
        _strategies = new Dictionary<CustomerType, IDiscountStrategy>
        {
            { CustomerType.Regular, new RegularDiscount() },
            { CustomerType.Silver, new SilverDiscount() },
            { CustomerType.Gold, new GoldDiscount() }
        };
    }

    public double CalculateDiscount(CustomerType customerType, double amount)
    {
        if (_strategies.TryGetValue(customerType, out var strategy))
        {
            return strategy.ApplyDiscount(amount);
        }

        throw new ArgumentException("Неизвестный тип клиента");
    }
}

//02 
public interface IWorkable
{
    void Work();
}

public interface IEatable
{
    void Eat();
}

public interface ISleepable
{
    void Sleep();
}

public class HumanWorker : IWorkable, IEatable, ISleepable
{
    public void Work()
    {
        Console.WriteLine("Human is working...");
    }

    public void Eat()
    {
        Console.WriteLine("Human is eating...");
    }

    public void Sleep()
    {
        Console.WriteLine("Human is sleeping...");
    }
}

public class RobotWorker : IWorkable
{
    public void Work()
    {
        Console.WriteLine("Robot is working...");
    }
}

//03
public interface IMessageSender
{
    void Send(string message);
}

public class EmailService : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Отправка Email: {message}");
    }
}

public class SmsService : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Отправка SMS: {message}");
    }
}

public class Notification
{
    private readonly IMessageSender _messageSender;

    public Notification(IMessageSender messageSender)
    {
        _messageSender = messageSender;
    }

    public void Send(string message)
    {
        _messageSender.Send(message);
    }
}
