//1
using HW5;
using System.Diagnostics;

//var ctSource = new CancellationTokenSource();

//Task job1 = Task.Run(() => MyTasks.Task1Async(ctSource.Token));
//Task job2 = Task.Run(() => MyTasks.Task2Async(ctSource.Token));
//Task job3 = Task.Run(() => MyTasks.Task3Async(ctSource.Token));
//Task job4 = Task.Run(() => MyTasks.Task4Async(ctSource.Token));
//Task job5 = Task.Run(() => MyTasks.Task5Async(ctSource.Token));

//Console.WriteLine("Type 'stop' to cancel all tasks");

//while (true)
//{
//    string? cmd = Console.ReadLine();
//    if (cmd == "stop")
//    {
//        ctSource.Cancel();
//        Console.WriteLine("Cancellation requested...");
//        break;
//    }
//}

//await Task.WhenAll(job1, job2, job3, job4, job5);
//Console.WriteLine("Усі задачі завершено");


//2

Console.WriteLine("Generating data...");
Random rnd = new Random();
List<int> values = new();

for (int idx = 0; idx < 10_000_000; idx++)
{
    values.Add(rnd.Next(1, 1000));
}

Console.WriteLine("Data ready...");
Console.WriteLine();

Stopwatch timer = new Stopwatch();


timer.Start();

var plinqOutcome = values
    .AsParallel()
    .Where(n => n % 2 == 0)
    .Select(n => n * n)
    .OrderBy(n => n)
    .ToList();
timer.Stop();

Console.WriteLine($"PLINQ time: {timer.ElapsedMilliseconds} ms");
Console.WriteLine($"PLINQ count: {plinqOutcome.Count}");
Console.WriteLine();


timer.Restart();

var linqOutcome = values
    .Where(n => n % 2 == 0)
    .Select(n => n * n)
    .OrderBy(n => n)
    .ToList();
timer.Stop();

Console.WriteLine($"LINQ time:  {timer.ElapsedMilliseconds} ms");
Console.WriteLine($"LINQ count: {linqOutcome.Count}");
Console.WriteLine();


Console.WriteLine("Parallelism Degree Test");

for (int level = 1; level <= 8; level++)
{
    timer.Restart();
    var degreeOutcome = values
        .AsParallel()
        .WithDegreeOfParallelism(level)
        .Where(n => n % 2 == 0)
        .Select(n => n * n)
        .OrderBy(n => n)
        .ToList();
    timer.Stop();

    Console.WriteLine($"Threads: {level}, Time: {timer.ElapsedMilliseconds} ms");
}
Console.WriteLine();


Console.WriteLine("No AsOrdered:");
values
    .Take(20)
    .AsParallel()
    .Select(n =>
    {
        Thread.Sleep(100);
        return n;
    })
    .ForAll(n => Console.Write($"{n} "));

Console.WriteLine();
Console.WriteLine();


Console.WriteLine("Using AsOrdered:");

var sortedOutcome = values
    .Take(20)
    .AsParallel()
    .AsOrdered()
    .Select(n =>
    {
        Thread.Sleep(100);
        return n;
    });
foreach (var entry in sortedOutcome)
{
    Console.Write($"{entry} ");
}

Console.WriteLine();
Console.WriteLine();


Console.WriteLine("AutoBuffered");

values
    .Take(20)
    .AsParallel()
    .WithMergeOptions(ParallelMergeOptions.AutoBuffered)
    .Select(n =>
    {
        Thread.Sleep(100);
        return n;
    })
    .ForAll(n => Console.Write($"{n} "));
Console.WriteLine();
Console.WriteLine();


Console.WriteLine("NotBuffered");

values
    .Take(20)
    .AsParallel()
    .WithMergeOptions(ParallelMergeOptions.NotBuffered)
    .Select(n =>
    {
        Thread.Sleep(100);
        return n;
    })
    .ForAll(n => Console.Write($"{n} "));
Console.WriteLine();
Console.WriteLine();


Console.WriteLine("FullyBuffered");

values
    .Take(20)
    .AsParallel()
    .WithMergeOptions(ParallelMergeOptions.FullyBuffered)
    .Select(n =>
    {
        Thread.Sleep(100);
        return n;
    })
    .ForAll(n => Console.Write($"{n} "));
Console.WriteLine();
Console.WriteLine();



Console.WriteLine("ForAll usage:");

values
    .Take(20)
    .AsParallel()
    .ForAll(n =>
    {
        Console.WriteLine(
            $"Number {n} Thread {Thread.CurrentThread.ManagedThreadId}");
    });
Console.WriteLine();

Console.WriteLine("Done...");