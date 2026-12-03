using System;
using System.Collections.Generic;

class GratitudeActivity : Activity
{
    private List<string> _prompts;

    public GratitudeActivity()
        : base("Gratitude Activity",
            "Slow down and recognize the blessings, people, and moments you are grateful for. "
            + "Write or think about your answers with care.")
    {
        _prompts = new List<string>
        {
            "Name a small thing that made you smile recently.",
            "What is something about your home that you appreciate?",
            "Who has encouraged you, and what did they do?",
            "What ability or talent are you grateful to have?",
            "What lesson from a difficult experience are you grateful for?",
            "What is something in nature that you enjoy?",
            "What is a memory that brings you comfort?",
            "What opportunity are you grateful for today?"
        };
    }

    protected override void DoActivity()
    {
        Console.WriteLine("\nChoose a prompt and reflect:");
        string prompt = _prompts[Random.Shared.Next(_prompts.Count)];
        Console.WriteLine("\n--- " + prompt + " ---");
        Console.WriteLine("\nTake time to think, or write your response in a journal.");
        ShowPauseAnimation(_duration);
        Console.WriteLine("\nThank you for taking time to notice what you are grateful for.");
    }
}
