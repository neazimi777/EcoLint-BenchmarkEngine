namespace EcoLint.Core
{
    public class BenchmarkResult
    {
        public BenchmarkResult(string name, double averageTimeSeconds, double averagePowerWatts, double averageEnergyJoules)
        {
            Name = name;
            AverageTimeSeconds = averageTimeSeconds;
            AveragePowerWatts = averagePowerWatts;
            AverageEnergyJoules = averageEnergyJoules;
        }

        public string Name { get; private set; }
        public double AverageTimeSeconds { get; private set; }
        public double AveragePowerWatts { get; private set; }
        public double AverageEnergyJoules { get; private set; }
        public override string ToString()
        {
            return $"{Name}: {AverageEnergyJoules:F4} Joules ({AverageTimeSeconds:F4}s @ {AveragePowerWatts:F2}W)";
        }
    }
}

