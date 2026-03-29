using System;
using System.Threading;

public class Philosopher
{
    private int id;
    private Table table;
    private Random rand = new Random();

    public Philosopher(int id, Table table)
    {
        this.id = id;
        this.table = table;
    }

    public void Run()
    {
        while (true)
        {
            Think();
            Eat();
        }
    }

    private void Think()
    {
        Logger.Log(id, "thinking");
        Thread.Sleep(rand.Next(500, 1500));
    }

    private void Eat()
    {
        int left = id;
        int right = (id + 1) % table.Forks.Length;

        if (id == 0)
        {
            Pick(right);
            Pick(left);
        }
        else
        {
            Pick(left);
            Pick(right);
        }

        Logger.Log(id, "eating");
        Thread.Sleep(rand.Next(500, 1500));

        table.Forks[left].Release();
        table.Forks[right].Release();

        Logger.Log(id, "put down forks");
    }

    private void Pick(int fork)
    {
        table.Forks[fork].Wait();
        Logger.Log(id, $"picked fork {fork}");
    }
}