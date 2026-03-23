using System;

class Program
{
    
    delegate double Calculate(double a, double b);

    static void Main()
    {
        
        Calculate add = Add;
        Calculate sub = Subtract;
        Calculate mul = Multiply;
        Calculate div = Divide;
        Calculate mod = Modulus;

        double num1 = 20;
        double num2 = 5;

        Console.WriteLine("Addition: " + add(num1, num2));
        Console.WriteLine("Subtraction: " + sub(num1, num2));
        Console.WriteLine("Multiplication: " + mul(num1, num2));
        Console.WriteLine("Division: " + div(num1, num2));
        Console.WriteLine("Modulus: " + mod(num1, num2));
    }

    static double Add(double a, double b)
    {
        return a + b;
    }

    static double Subtract(double a, double b)
    {
        return a - b;
    }

    static double Multiply(double a, double b)
    {
        return a * b;
    }

    static double Divide(double a, double b)
    {
        return a / b;
    }

    static double Modulus(double a, double b)
    {
        return a % b;
    }
}
class program
{
    delegate void mydelegate();

    static void main()
    {
        mydelegate obj = method1;
        obj += method2;
        obj += method3;

        obj();
        static void method1()
        {
            Console.WriteLine("Methos 1 is excuted");
        }
        static void method2() {
            Console.WriteLine("Method 2 is excuted");

    }
        static void method3()
        {
            Console.WriteLine("");
        }
} 