using System;
using System.Diagnostics;
using System.Threading;

class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
            "Relax and focus on your breathing. Watch the tree grow as you breathe in "
            + "and gently settle as you breathe out.")
    {
    }

    protected override void DoActivity()
    {
        Stopwatch session = Stopwatch.StartNew();
        int cycle = 0;

        while (session.Elapsed.TotalSeconds < _duration)
        {
            double remaining = _duration - session.Elapsed.TotalSeconds;
            if (remaining <= 0) break;

            int phaseSeconds = Math.Min(4, (int)Math.Ceiling(remaining));
            Console.WriteLine("\nBreathe in slowly...");
            AnimateTree(cycle++, true, phaseSeconds, session);

            remaining = _duration - session.Elapsed.TotalSeconds;
            if (remaining <= 0) break;

            phaseSeconds = Math.Min(4, (int)Math.Ceiling(remaining));
            Console.WriteLine("\nBreathe out gently...");
            AnimateTree(cycle++, false, phaseSeconds, session);
        }
    }

    private void AnimateTree(int cycle, bool growing, int phaseSeconds, Stopwatch session)
    {
        string[] treeFrames =
        {
            "       *       \n      /|\\      \n       |       \n      / \\      ",
            "      ***      \n     /|||\\     \n       ||      \n      /  \\     ",
            "     *****     \n    /|||||\\    \n      |||      \n     /   \\    ",
            "    *******    \n   /|||||||\\   \n      |||      \n     /   \\    "
        };

        int frameCount = growing ? treeFrames.Length : treeFrames.Length;
        Stopwatch phase = Stopwatch.StartNew();
        int frame = 0;

        while (phase.Elapsed.TotalSeconds < phaseSeconds
            && session.Elapsed.TotalSeconds < _duration)
        {
            int selected = growing ? frame % frameCount : (frameCount - 1 - frame % frameCount);
            Console.WriteLine(treeFrames[selected]);
            Console.WriteLine($"Breathing cycle {cycle + 1}");
            Thread.Sleep(750);
            Console.Write("\r                              \r");
            frame++;
        }
    }
}
