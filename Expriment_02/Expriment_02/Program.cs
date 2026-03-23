// See https://aka.ms/new-console-template for more information

using System;

// --------------------------------------------------
// Encapsulation
class Expriment_02
{
    private int marks;   

    public void SetMarks(int m)
    {
        marks = m;
    }

    public int GetMarks()
    {
        return marks;
    }
}

// --------------------------------------------------
// Abstraction
abstract class Animal
{
    public abstract void Sound();
}

class Dog : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Dog Barks");
    }
}

// --------------------------------------------------
// Inheritance
class Parent
{
    public void Show()
    {
        Console.WriteLine("This is Parent Class");
    }
}

class Child : Parent
{
    public void Display()
    {
        Console.WriteLine("This is Child Class");
    }
}

// --------------------------------------------------
// Polymorphism
class MathOperation
{
    // Method Overloading
    public int Add(int a, int b)
    {
        return a + b;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }
}

// --------------------------------------------------
class Program
{
    static void Main()
    {
        Console.WriteLine("===== OOP Concepts in C# =====");

        // --------------------------------------------------
        Console.WriteLine("\n------ Encapsulation ------");

        Expriment_02 s = new Expriment_02();
        s.SetMarks(90);
        Console.WriteLine("Marks: " + s.GetMarks());

        // --------------------------------------------------
        Console.WriteLine("\n------ Abstraction ------");

        Dog d = new Dog();
        d.Sound();

        // --------------------------------------------------
        Console.WriteLine("\n------ Inheritance ------");

        Child c = new Child();
        c.Show();
        c.Display();

        // --------------------------------------------------
        Console.WriteLine("\n------ Polymorphism (Method Overloading) ------");

        MathOperation m = new MathOperation();
        Console.WriteLine("Int Addition: " + m.Add(5, 10));
        Console.WriteLine("Double Addition: " + m.Add(5.5, 2.5));

        // --------------------------------------------------
        Console.WriteLine("\nProgram Finished.");
    }
}
