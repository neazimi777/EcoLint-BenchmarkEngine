using System;
using EcoLint.Infrastructure.Sensors;
using EcoLint.DomainService;
using EcoLint.DomainService.Benchmarks;


namespace BenchmarkEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("[Infrastructure] Initializing Cyber-Physical Hardware Layer...");
            var powerMeter = new LibrePowerMeter();

            var runner = new BenchmarkRunner(powerMeter);

            var consoleReporter = new ConsoleResultReporter();
            var csvReporter = new CsvResultReporter();

            var linqBenchmark = new LinqBenchmark();
            var loopBenchmark = new LoopBenchmark();

            Console.WriteLine("\n[Running Isolated Benchmarking] LINQ Pipeline (Where + Sum)...");
            var linqResult = runner.Run(linqBenchmark);

            Console.WriteLine("\n[Running Isolated Benchmarking] Imperative For-Loop...");
            var loopResult = runner.Run(loopBenchmark);

            consoleReporter.Report(linqResult, loopResult);
            csvReporter.Report(linqResult, loopResult);

            Console.WriteLine("\n[Process Completed] Press any key to exit EcoLint Auditing...");
            Console.ReadKey();
        }
    }
}