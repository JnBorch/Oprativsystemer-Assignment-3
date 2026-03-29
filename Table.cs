using System.Threading;

public class Table
{
    public SemaphoreSlim[] Forks { get; }

    public Table(int count)
    {
        Forks = new SemaphoreSlim[count];
        for (int i = 0; i < count; i++)
            Forks[i] = new SemaphoreSlim(1, 1);
    }
}