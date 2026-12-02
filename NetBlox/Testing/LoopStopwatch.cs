using System.Diagnostics;

namespace NetBlox.Testing;

public class LoopStopwatch
{
    public Stopwatch MasterStopwatch = new Stopwatch();
    public List<Stopwatch> StopwatchesByIterations = new List<Stopwatch>();
    public bool Tracing = true;
    public int Iterations = 0;

    private string? lastIterationName;
    private Stopwatch? lastIterationStopwatch;

    public void EnterLoop()
    {
        if (Tracing)
        {
            Trace.TraceInformation("--- LoopStopwatch: entering loop...");
        }
        MasterStopwatch.Restart();
    }

    public void EnterIteration(string name)
    {
        lastIterationStopwatch?.Stop();

        Stopwatch stopwatch = new Stopwatch();
        StopwatchesByIterations.Add(stopwatch);

        if (lastIterationName != null && lastIterationStopwatch != null && Tracing)
        {
            Trace.TraceInformation(
                $"--- LoopStopwatch: ending iteration \"{lastIterationName}\". Total time: " + 
                $"{Math.Floor(lastIterationStopwatch.Elapsed.TotalMinutes)}:{lastIterationStopwatch.Elapsed.Seconds}.{lastIterationStopwatch.Elapsed.Milliseconds}!");
        }

        lastIterationName = name;
        lastIterationStopwatch = stopwatch;
        Iterations++;

        stopwatch.Restart();

        if (Tracing)
        {
            Trace.TraceInformation(
                $"--- LoopStopwatch: beginning iteration \"{lastIterationName}\"...");
        }
    }

    public void LeaveLoop()
    {
        MasterStopwatch.Stop();
        if (Tracing)
        {
            if (lastIterationName != null && lastIterationStopwatch != null)
            {
                Trace.TraceInformation(
                    $"--- LoopStopwatch: ending iteration \"{lastIterationName}\". Total time: " + 
                    $"{Math.Floor(lastIterationStopwatch.Elapsed.TotalMinutes)}:{lastIterationStopwatch.Elapsed.Seconds}.{lastIterationStopwatch.Elapsed.Milliseconds}!");
            }
            Trace.TraceInformation(
                $"--- LoopStopwatch: finishing loop at {Iterations} iterations. Total time: " + 
                $"{Math.Floor(MasterStopwatch.Elapsed.TotalMinutes)}:{MasterStopwatch.Elapsed.Seconds}.{MasterStopwatch.Elapsed.Milliseconds}!");
        }
    }
}