Thread.Sleep(3000);
Console.WriteLine("Process 2 started");

var mutex = new Mutex(false, "Global\\MyMutex");
Console.WriteLine("Process 2 waiting mutex...");
mutex.WaitOne();

Console.WriteLine("Process 2 acquired mutex");
Semaphore semaphore = new Semaphore(3, 3);

List<Thread> threads = new List<Thread>();
for (int i = 0; i < 20; i++)
{
    int threadId = i;
    Thread t = new Thread(() =>
    {
        semaphore.WaitOne();
        Console.WriteLine($"Thread {threadId} started");

        Thread.Sleep(1000);
        Console.WriteLine($"Thread {threadId} finished");

        semaphore.Release();
    });
    threads.Add(t);
    t.Start();
}
foreach (Thread t in threads)
{
    t.Join();
}
Console.WriteLine("All threads completed");
mutex.ReleaseMutex();
Console.WriteLine("Process 2 released mutex");

Console.ReadLine();