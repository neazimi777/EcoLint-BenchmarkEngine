using EcoLint.Domain;
using EcoLint.DomainService.Interface;
using System;
using System.IO;
using System.Text;

namespace EcoLint.DomainService
{
    public class CsvResultReporter : IResultReporter
    {
        private readonly string _filePath;

        public CsvResultReporter(string fileName = "EcoLint_Telemetry_Results.csv")
        {
            _filePath = fileName;
            EnsureHeader();
        }

        private void EnsureHeader()
        {
            if (!File.Exists(_filePath))
            {
                var header = "Scenario,Algorithm,InputSize,Time(s),ActivePower(W),IdlePower(W),Energy(J),CV(%)\n";
                File.WriteAllText(_filePath, header, Encoding.UTF8);
            }
        }

        public void Report(Benchmark baselineScenarioA, Benchmark optimizedScenarioB)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Baseline,{baselineScenarioA.Name},{baselineScenarioA.InputSize},{baselineScenarioA.AverageTimeSeconds:F4},{baselineScenarioA.AveragePowerWatts:F2},{baselineScenarioA.BaselinePowerWatts:F2},{baselineScenarioA.AverageEnergyJoules:F4},{baselineScenarioA.CoefficientOfVariation:F2}");
            sb.AppendLine($"Optimized,{optimizedScenarioB.Name},{optimizedScenarioB.InputSize},{optimizedScenarioB.AverageTimeSeconds:F4},{optimizedScenarioB.AveragePowerWatts:F2},{optimizedScenarioB.BaselinePowerWatts:F2},{optimizedScenarioB.AverageEnergyJoules:F4},{optimizedScenarioB.CoefficientOfVariation:F2}");

            File.AppendAllText(_filePath, sb.ToString());
            Console.WriteLine($"[EcoLint Telemetry: Data successfully saved to {_filePath}]");
        }
    }
}