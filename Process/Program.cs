
var mutex = new Mutex(false, "Global\\MyMutex");

while (true)
{
    mutex.WaitOne();
    Console.WriteLine("Working...");
    Thread.Sleep(1000);
    mutex.ReleaseMutex();
}
