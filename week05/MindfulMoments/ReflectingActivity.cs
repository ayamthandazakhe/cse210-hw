using System;
using System.Collections.Generic;
using System.Diagnostics;

class ReflectingActivity : Activity
{
    private readonly List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a moment when you felt proud of yourself.",
        "Think of someone who has helped you become a better person.",
        "Remember a time when you overcame a difficult challenge.",
        "Think of a small moment that made you smile recently."
    };

    private readonly List<string> _questions = new List<string>
    {
        "Why was this moment important to you?",
        "How did you feel before, during and after it?",
        "What strength did you discover in yourself?",
        "Who helped make this experience possible?",
        "What did this experience teach you?",
        "How could you use what you learned in the future?",
        "What would you say to someone in the same situation?"
    };

    private readonly Random _random = new Random();

    public ReflectingActivity()
        : base("Reflection Activity",
               "Think deeply about meaningful moments and recognize what you can learn from them.")
    {
    }

    protected override void PerformActivity()
    {
        int totalSeconds = Duration * 60;
        Stopwatch timer = Stopwatch.StartNew();

        string prompt = _prompts[_random.Next(_prompts.Count)];
        Console.WriteLine("\nConsider this prompt:");
        Console.WriteLine($"> {prompt}");
        Console.WriteLine("\nTake a few seconds to think about it.");
        ShowCountdown(5);

        Console.WriteLine("\nReflection questions:");

        while (timer.Elapsed.TotalSeconds < totalSeconds)
        {
            string question = _questions[_random.Next(_questions.Count)];
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n- {question}");
            Console.ResetColor();

            int remaining = totalSeconds - (int)timer.Elapsed.TotalSeconds;
            int pause = Math.Min(8, remaining);
            if (pause > 0)
                ShowSpinner(pause);

            int elapsed = Math.Min((int)timer.Elapsed.TotalSeconds, totalSeconds);
            ShowProgressBar(elapsed, totalSeconds);
        }

        Console.WriteLine("\nThank yourself for taking time to reflect.");
    }
}
