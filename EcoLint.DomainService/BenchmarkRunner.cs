using EcoLint.Domain;
using EcoLint.Domain.Interface;
using EcoLint.DomainService.Interface;
using System.Diagnostics;

namespace EcoLint.DomainService
{
    public class BenchmarkRunner
    {
        private readonly IPowerMeter _powerMeter;
        private const int Iterations = 30;

        public BenchmarkRunner(IPowerMeter powerMeter)
        {
            _powerMeter = powerMeter ?? throw new ArgumentNullException(nameof(powerMeter));
        }

        public Benchmark Run(IBenchmark benchmark)
        {
            Console.WriteLine($"\n[Running Isolated Benchmarking] {benchmark.Name}...");
            benchmark.Setup();

            benchmark.Execute();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(1500);

            var times = new List<double>();
            var energies = new List<double>();
            var activePowers = new List<double>();
            var idlePowers = new List<double>();

            for (int i = 0; i < Iterations; i++)
            {
                double pIdle = _powerMeter.GetCurrentPowerWatts();
                idlePowers.Add(pIdle);

                var sw = Stopwatch.StartNew();

                double dynamicEnergyAccumulator = 0;
                int samples = 0;
                double localPowerSum = 0;

                while (sw.ElapsedMilliseconds < 200)
                {
                    double pLoad = _powerMeter.GetCurrentPowerWatts();
                    localPowerSum += pLoad;
                    samples++;

                    double dt = 0.01; 
                    if (pLoad > pIdle)
                    {
                        dynamicEnergyAccumulator += (pLoad - pIdle) * dt;
                    }

                    benchmark.Execute();
                }
                sw.Stop();

                double executionTime = sw.Elapsed.TotalSeconds;
                times.Add(executionTime);
                energies.Add(dynamicEnergyAccumulator);
                activePowers.Add(localPowerSum / samples);

                Thread.Sleep(200); 
            }

            benchmark.Cleanup();

            double avgEnergy = energies.Average();
            double sumOfSquares = energies.Sum(e => Math.Pow(e - avgEnergy, 2));
            double stdDev = Math.Sqrt(sumOfSquares / Iterations);
            double cv = avgEnergy > 0 ? (stdDev / avgEnergy) * 100 : 0;

            return new Benchmark(
                benchmark.Name,
                benchmark.InputSize,
                times.Average(),
                activePowers.Average(),
                avgEnergy,
                idlePowers.Average(),
                cv
            );
        }
    }
}