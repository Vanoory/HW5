using System;
using System.Collections.Generic;
using System.Text;
namespace HW5
{
    public static class MyTasks
    {
        public static async Task Task1Async(CancellationToken token)
        {
            int count = 0;
            try
            {
                while (true)
                {
                    count++;
                    Console.WriteLine($"Task 1: Counter = {count}");
                    await Task.Delay(1000, token);
                    token.ThrowIfCancellationRequested();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Task 1 cancellation requested...");
                Console.WriteLine("Task 1 finished");
            }
        }
        public static async Task Task2Async(CancellationToken token)
        {
            int count = 0;
            try
            {
                while (true)
                {
                    count++;
                    Console.WriteLine($"Task 2: Counter = {count}");
                    await Task.Delay(1000, token);
                    token.ThrowIfCancellationRequested();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Task 2 cancellation requested...");
                Console.WriteLine("Task 2 finished");
            }
        }
        public static async Task Task3Async(CancellationToken token)
        {
            int count = 0;
            try
            {
                while (true)
                {
                    count++;
                    Console.WriteLine($"Task 3: Counter = {count}");
                    await Task.Delay(1000, token);
                    token.ThrowIfCancellationRequested();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Task 3 cancellation requested...");
                Console.WriteLine("Task 3 finished");
            }
        }
        public static async Task Task4Async(CancellationToken token)
        {
            int count = 0;
            try
            {
                while (true)
                {
                    count++;
                    Console.WriteLine($"Task 4: Counter = {count}");
                    await Task.Delay(1000, token);
                    token.ThrowIfCancellationRequested();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Task 4 cancellation requested...");
                Console.WriteLine("Task 4 finished");
            }
        }
        public static async Task Task5Async(CancellationToken token)
        {
            int count = 0;
            try
            {
                while (true)
                {
                    count++;
                    Console.WriteLine($"Task 5: Counter = {count}");
                    await Task.Delay(1000, token);
                    token.ThrowIfCancellationRequested();
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Task 5 cancellation requested...");
                Console.WriteLine("Task 5 finished");
            }
        }
    }
}