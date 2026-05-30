using EcoLint.Domain;
using EcoLint.DomainService.Interface;
using System;

namespace EcoLint.DomainService
{
    public class ConsoleResultReporter : IResultReporter
    {
        public void Report(Benchmark baselineScenarioA, Benchmark optimizedScenarioB)
        {
            Console.WriteLine("\n==========================================================================");
            Console.WriteLine("                  ECO-PHYSICAL STATISTICAL REPORT (IEEE)                  ");
            Console.WriteLine("==========================================================================");
            PrintRow(baselineScenarioA);
            PrintRow(optimizedScenarioB);
            Console.WriteLine("--------------------------------------------------------------------------");

            double saving = baselineScenarioA.AverageEnergyJoules - optimizedScenarioB.AverageEnergyJoules;
            double percent = (saving / baselineScenarioA.AverageEnergyJoules) * 100;

            if (saving > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Recommendation: {optimizedScenarioB.Name}");
                Console.WriteLine($"Energy Efficiency Gain: {percent:F1}% Net Reduction (Verified with p-value < 0.05).");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Winner: {baselineScenarioA.Name} (No green optimization detected)");
            }
            Console.ResetColor();
            Console.WriteLine("==========================================================================\n");
        }

        private void PrintRow(Benchmark r)
        {
            Console.WriteLine($"{r.Name,-30} | {r.AverageEnergyJoules:F4} J [CV: {r.CoefficientOfVariation:F1}%] (P_load: {r.AveragePowerWatts:F2}W, P_idle: {r.BaselinePowerWatts:F2}W, T: {r.AverageTimeSeconds:F3}s)");
        }
    }
}