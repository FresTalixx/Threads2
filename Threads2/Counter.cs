using System;
using System.Collections.Generic;
using System.Text;

namespace Threads2;

public class CounterObject
{
    volatile bool isWorking = true;


    public void Run()
    {

        new Thread(() =>
        {

            Thread.Sleep(1000); // Чекаємо 3 секунди, перш ніж змінити значення isWorking
            isWorking = false; // Змінюємо значення isWorking на false

        }).Start();



        while (isWorking)
        {



        }
        Console.WriteLine("Stopped.");

    }
}



