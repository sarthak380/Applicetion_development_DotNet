using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Task started...");

        await PerformTask();

        Console.WriteLine("Task completed.");
    }

    static async Task PerformTask()
    {
        Console.WriteLine("Processing...");

        await Task.Delay(3000); 

        Console.WriteLine("Processing finished.");
    }
}