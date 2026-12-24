using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace SmartHome.BlockCode.Benchmark;

public class Program
{
    public static void Main(string[] args)
    {
        var summaries = BenchmarkRunner.Run(typeof(Program).Assembly);
    }
}