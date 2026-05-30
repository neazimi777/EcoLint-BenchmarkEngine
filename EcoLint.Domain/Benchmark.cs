namespace EcoLint.Domain
{
    public class Benchmark
    {
        public Benchmark(
            string name,
            int inputSize,
            double averageTimeSeconds,
            double averagePowerWatts,
            double averageEnergyJoules,
            double baselinePowerWatts,
            double coefficientOfVariation)
        {
            Name = name;
            InputSize = inputSize;
            AverageTimeSeconds = averageTimeSeconds;
            AveragePowerWatts = averagePowerWatts;
            AverageEnergyJoules = averageEnergyJoules;
            BaselinePowerWatts = baselinePowerWatts;
            CoefficientOfVariation = coefficientOfVariation;
        }

        public string Name { get; private set; }
        public int InputSize { get; private set; }
        public double AverageTimeSeconds { get; private set; }
        public double AveragePowerWatts { get; private set; }
        public double AverageEnergyJoules { get; private set; }
        public double BaselinePowerWatts { get; private set; }
        public double CoefficientOfVariation { get; private set; }

        public override string ToString()
        {
            return $"{Name} (N={InputSize}): {AverageEnergyJoules:F4} Joules [CV: {CoefficientOfVariation:F2}%] ({AverageTimeSeconds:F4}s | Active: {AveragePowerWatts:F2}W | Idle: {BaselinePowerWatts:F2}W)";
        }
    }
}

