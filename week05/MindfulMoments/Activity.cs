using System;
using System.Threading;

abstract class Activity
{
    // Private fields protect the data from being changed directly by other classes.
    private string _name;
    private string _description;
    private int _duration;

    // Derived classes can read the duration, but cannot change it directly.
    protected int Duration
    {
        get { return _duration; }
    }

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    // Shared workflow inherited by every activity.
    public int Run()
    {
        Console.WriteLine($"\n{_name}");
        Console.WriteLine(_description);
        _duration = AskForDuration();

        DisplayStartingMessage();
        PerformActivity();
        DisplayEndingMessage();

        SessionLogger.Save(_name, _duration);
        return _duration;
    }

    private int AskForDuration()
    {
        while (true)
        {
            Console.Write("How long, in minutes, would you like for this activity? ");
            string answer = Console.ReadLine() ?? "";

            if (int.TryParse(answer, out int minutes) && minutes >= 1 && minutes <= 60)
            {
                return minutes;
            }

            Console.WriteLine("Please enter a whole number from 1 to 60.");
        }
    }

    protected void DisplayStartingMessage()
    {
        Console.WriteLine("\nPrepare to begin...");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have {_duration} minute(s). Make this time yours.");
        Console.WriteLine("Press Enter when you are ready.");
        Console.ReadLine();
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done. You completed the " + _name + ".");
        ShowSpinner(2);
        Console.WriteLine("\nTake this calm feeling with you.");
    }

    // Shared animation: a spinner used by the start/end messages.
    protected void ShowSpinner(int seconds)
    {
        char[] frames = { '|', '/', '-', '\\' };

        for (int i = 0; i < seconds * 4; i++)
        {
            Console.Write(frames[i % frames.Length]);
            Thread.Sleep(250);
            Console.Write("\b");
        }
    }

    // Shared countdown used by breathing, reflection and listing activities.
    protected void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i + " ");
            Thread.Sleep(1000);
        }
        Console.WriteLine();
    }

    protected void ShowProgressBar(int current, int total)
    {
        int width = 20;
        int filled = total <= 0 ? width : (int)((double)current / total * width);
        filled = Math.Clamp(filled, 0, width);

        Console.Write("[");
        Console.Write(new string('#', filled));
        Console.Write(new string('-', width - filled));
        Console.Write($"] {current}/{total} seconds");
        Console.WriteLine();
    }

    // Each child class must provide its own activity behaviour.
    protected abstract void PerformActivity();
}
