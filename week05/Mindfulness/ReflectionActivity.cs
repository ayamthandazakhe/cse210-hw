using System;
using System.Collections.Generic;
using System.Diagnostics;

class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectionActivity()
        : base("Reflection Activity",
            "Reflect on times in your life when you have shown strength, resilience, or goodness. "
            + "Think deeply about what these experiences taught you.")
    {
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you felt the Holy Ghost.",
            "Think of a time when you accomplished something meaningful.",
            "Think of a time when you overcame a challenge.",
            "Think of a time when someone showed kindness to you.",
            "Think of a time when you made someone feel welcome."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "How did you feel during this experience?",
            "What did you learn from this experience?",
            "How did this experience help you grow?",
            "What can you do to remember this experience?",
            "How did this experience influence your decisions?",
            "What strength did you demonstrate during this experience?",
            "How can you apply what you learned in the future?",
            "How did this experience help you become a better person?",
            "What would you do differently if you experienced this again?"
        };
    }

    protected override void DoActivity()
    {
        Console.WriteLine("\nConsider the following prompt:");
        Console.WriteLine("\n--- " + _prompts[Random.Shared.Next(_prompts.Count)] + " ---");
        Console.WriteLine("\nPress Enter when you are ready to begin.");
        Console.ReadLine();

        Stopwatch session = Stopwatch.StartNew();
        List<string> shuffled = new List<string>(_questions);

        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        int index = 0;
        while (session.Elapsed.TotalSeconds < _duration)
        {
            Console.WriteLine("\n" + shuffled[index % shuffled.Count]);
            ShowTimedAnimation(session, 5);
            index++;
        }
    }

    private void ShowTimedAnimation(Stopwatch session, int maxSeconds)
    {
        string[] animation = { ".", "..", "...", "...." };
        Stopwatch pause = Stopwatch.StartNew();
        int index = 0;

        while (pause.Elapsed.TotalSeconds < maxSeconds
            && session.Elapsed.TotalSeconds < _duration)
        {
            Console.Write(animation[index % animation.Length]);
            System.Threading.Thread.Sleep(250);
            Console.Write("\r    \r");
            index++;
        }
    }
}
