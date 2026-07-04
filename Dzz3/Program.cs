//Console.WriteLine("Process 1 started");

//var mutex = new Mutex(false, "Global\\MyMutex");
//Console.WriteLine("Process 1 waiting mutex...");
//mutex.WaitOne();

//Console.WriteLine("Process 1 acquired mutex");
//Thread.Sleep(20000);

//Console.WriteLine("Process 1 releasing mutex");
//mutex.ReleaseMutex();

//Console.WriteLine("Process 1 waiting second process...");
//mutex.WaitOne();

//Console.WriteLine("Second process finished its work");
//mutex.ReleaseMutex();

//Console.WriteLine("Process 1 finished");

Console.WriteLine("ManualResetEvent Demo");
ManualResetEvent mre = new ManualResetEvent(true);
bool isRunning = true;
void Worker(int id)
{
    while (isRunning)
    {
        mre.WaitOne();
        Console.WriteLine($"Process {id} working");
        Thread.Sleep(1000);
    }
    Console.WriteLine($"Process {id} finished");
}
List<Thread> threads = new List<Thread>();
for (int i = 0; i < 5; i++)
{
    int threadId = i;
    Thread t = new Thread(() =>
    {
        Worker(threadId);
    });
    threads.Add(t);
    t.Start();
}
Console.WriteLine("P - Pause");
Console.WriteLine("R - Start work");
Console.WriteLine("Q - Exit");
while (true)
{
    var key = Console.ReadKey(true);
    if (key.Key == ConsoleKey.P)
    {
        mre.Reset();
        Console.WriteLine("Pause");
    }
    else if (key.Key == ConsoleKey.R)
    {
        mre.Set();
        Console.WriteLine("Working");
    }
    else if (key.Key == ConsoleKey.Q)
    {
        Console.WriteLine("Finishing programm...");
        isRunning = false;
        mre.Set();
        foreach (var t in threads)
        {
            t.Join();
        }
        break;
    }
}

Console.WriteLine("Programm is finished");
Console.ReadLine();