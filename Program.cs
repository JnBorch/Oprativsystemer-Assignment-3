using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("1. Run Dining Philosophers");
        Console.WriteLine("2. Run Mutex Demo");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            RunDining();
        }
        else if (choice == "2")
        {
            RunDemo();
        }
    }

    static void RunDining()
    {
        Console.Write("Number of philosophers: ");
        int count = int.Parse(Console.ReadLine());

        Table table = new Table(count);

        for (int i = 0; i < count; i++)
        {
            Philosopher p = new Philosopher(i, table);
            new Thread(p.Run).Start();
        }

        Console.ReadLine();
    }

    static void RunDemo()
    {
        SemaphoreSlim mutex = new SemaphoreSlim(1, 1);

        for (int i = 0; i < 5; i++)
        {
            int id = i;
            new Thread(() =>
            {
                mutex.Wait();
                Console.WriteLine($"Thread {id} entered");
                Thread.Sleep(1000);
                Console.WriteLine($"Thread {id} leaving");
                mutex.Release();
            }).Start();
        }

        Console.ReadLine();
    }
}