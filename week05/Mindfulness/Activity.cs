using System;
using System.Diagnostics;
using System.Threading;

abstract class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public void Run()
    {
        DisplayStartingMessage();
        DoActivity();
        ActivityTracker.Record(_name, _duration);
        DisplayEndingMessage();
    }

    protected abstract void DoActivity();

    protected void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n");
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            if (int.TryParse(Console.ReadLine(), out _duration) && _duration > 0)
                break;
            Console.WriteLine("Please enter a positive whole number.");
        }

        Console.WriteLine("\nPrepare to begin...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!");
        Console.WriteLine($"You completed the {_name}.");
        Console.WriteLine($"You spent {_duration} seconds on this activity.");
        Console.WriteLine("Your progress has been saved.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void ShowSpinner(int seconds)
    {
        string[] spinner = { "|", "/", "-", "\\" };
        Stopwatch timer = Stopwatch.StartNew();
        int index = 0;

        while (timer.Elapsed.TotalSeconds < seconds)
        {
            Console.Write(spinner[index % spinner.Length]);
            Thread.Sleep(200);
            Console.Write("\b \b");
            index++;
        }
    }

    protected void Countdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    protected void ShowPauseAnimation(int seconds)
    {
        string[] animation = { ".", "..", "...", "...." };
        Stopwatch timer = Stopwatch.StartNew();
        int index = 0;

        while (timer.Elapsed.TotalSeconds < seconds)
        {
            Console.Write(animation[index % animation.Length]);
            Thread.Sleep(250);
            Console.Write("\r    \r");
            index++;
        }
    }
}
