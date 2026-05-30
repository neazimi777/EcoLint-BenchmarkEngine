using EcoLint.Domain;

namespace EcoLint.DomainService.Interface
{
    public interface IResultReporter
    {
        void Report(Benchmark baselineScenarioA, Benchmark optimizedScenarioB);
    }
}