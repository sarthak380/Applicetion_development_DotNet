// See https://aka.ms/new-console-template for more information
abstract class Discount
{
    public abstract double Calculate(double amount);
}
class StudentDiscount : Discount
{
    public override double Calculate(double amount)
    {
        return amount * 0.10;
    }
}

class SeniorDiscount : Discount
{
    public override double Calculate(double amount)
    {
        return amount * 0.20;
    }
}
class Program
{
    static void Main()
    {
        Discount discount = new StudentDiscount();
        Console.WriteLine(discount.Calculate(1000));
    }
}
