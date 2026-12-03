using System;
using System.Diagnostics;
using System.Threading;

class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
               "Relax your body and focus on your breathing. Follow the instructions on screen.")
    {
    }

    protected override void PerformActivity()
    {
        int totalSeconds = Duration * 60;
        Stopwatch timer = Stopwatch.StartNew();
        int cycle = 1;

        while (timer.Elapsed.TotalSeconds < totalSeconds)
        {
            Console.WriteLine($"\nBreathing cycle {cycle}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Breathe IN slowly...");
            Console.ResetColor();
            CountBreath(4, totalSeconds, timer);

            if (timer.Elapsed.TotalSeconds >= totalSeconds)
                break;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Breathe OUT slowly...");
            Console.ResetColor();
            CountBreath(4, totalSeconds, timer);

            int elapsed = Math.Min((int)timer.Elapsed.TotalSeconds, totalSeconds);
            ShowProgressBar(elapsed, totalSeconds);
            cycle++;
        }

        Console.WriteLine("\nBreathing exercise complete.");
    }

    private void CountBreath(int seconds, int totalSeconds, Stopwatch timer)
    {
        for (int i = seconds; i > 0 && timer.Elapsed.TotalSeconds < totalSeconds; i--)
        {
            Console.Write(i + " ");
            Thread.Sleep(1000);
        }
        Console.WriteLine();
    }
}
