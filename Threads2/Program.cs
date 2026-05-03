using Threads2;

//Console.WriteLine("Hello, World!");

//var semaphore = new Semaphore(2, 2);

//var t1 = new Thread(() =>
//{
//    semaphore.WaitOne();
//    for (int i = 0; i < 10; i++)
//    {

//        Console.WriteLine("t1 - " + i);
//        Thread.Sleep(100);

//    }
//    semaphore.Release();
//});

//var t2 = new Thread(() =>
//{
//    semaphore.WaitOne();
//    for (int i = 0; i < 10; i++)
//    {

//        Console.WriteLine("t2 - " + i);
//        Thread.Sleep(100);

//    }
//    semaphore.Release();
//});

//var t3 = new Thread(() =>
//{
//    semaphore.WaitOne();
//    for (int i = 0; i < 10; i++)
//    {

//        Console.WriteLine("t3 - " + i);
//        Thread.Sleep(100);

//    }
//    semaphore.Release();
//});

//t1.Start();
//t2.Start();
//t3.Start();

//t1.Join();
//t2.Join();
//t3.Join();


//var counter = new CounterObject();
//counter.Run();




//Створити 10 потоків
//Кожен потік:
//виводить: "Потік X очікує"
//чекає доступу
//виводить: "Потік X почав роботу"
//працює ~2 секунди (Thread.Sleep)
//виводить: "Потік X завершив роботу"
//Забезпечити, щоб одночасно працювало не більше 3 потоків

//Обмеження:
//Використати Semaphore
//Не використовувати lock

//void CreateThread(int threadNum, Semaphore semaphore)
//{
//    var t = new Thread(() =>
//    {
//        Console.WriteLine($"Thread {threadNum} is waiting");
//        semaphore.WaitOne();
//        Console.WriteLine($"Thread {threadNum} started working");
//        Thread.Sleep(2000);
//        Console.WriteLine($"Thread {threadNum} finished working");
//        semaphore.Release();
//    });
//    t.Start();
//}

//var semophone = new Semaphore(3, 3);

//CreateThread(1, semophone);
//CreateThread(2, semophone);
//CreateThread(3, semophone);
//CreateThread(4, semophone);
//CreateThread(5, semophone);
//CreateThread(6, semophone);
//CreateThread(7, semophone);
//CreateThread(8, semophone);
//CreateThread(9, semophone);
//CreateThread(10, semophone);



//при натисканні клавіші 1 — звільнити Mutex (дозволити роботу іншому процесу)
//при натисканні клавіші 2 — захопити Mutex (заблокувати інший процес)
var mutex = new Mutex(false, "Global\\MyMutex");
bool hasMutex = false;
Console.WriteLine("Enter 1 to release the mutex, 2 to acquire the mutex");

while (true)
{
    
    var choice = Console.ReadKey().Key;

    if (choice == ConsoleKey.D1)
    {
        if (hasMutex == true)
        {
            mutex.ReleaseMutex();
            Console.WriteLine("Mutex released. Press '2' key to acquire it.");
            hasMutex = false;
        }
        
    }
    else if (choice == ConsoleKey.D2)
    {
        if (!hasMutex)
        {
            mutex.WaitOne();
            Console.WriteLine("Mutex acquired. Press '1' key to release it.");
            hasMutex = true;
        }
        
    }

}
