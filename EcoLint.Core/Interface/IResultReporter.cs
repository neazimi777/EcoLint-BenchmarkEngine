namespace EcoLint.Core.Interface
{
    public interface IResultReporter
    {
        void Report(BenchmarkResult baseline, BenchmarkResult competitor);
    }
}
